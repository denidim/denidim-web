// The script every page loads. Plain JavaScript, no library.
(function () {
    'use strict';

    // The cookie notice: pressing OK stores the consent cookie the server prepared and takes the
    // line away. The notice is drawn only until the visitor has accepted (_CookieConsentPartial).
    const banner = document.getElementById('cookieConsent');
    if (banner) {
        const button = banner.querySelector('button[data-cookie-string]');
        if (button) {
            button.addEventListener('click', function () {
                document.cookie = button.dataset.cookieString;
                banner.remove();
            });
        }
    }

    // The menu on a phone: the public pages' (_Header.cshtml, the button with three lines) and
    // the admin panel's (_AdminLayout.cshtml, the "Menu" button). The button opens and shuts
    // the list under the bar, and says which of the two it is to a screen reader. Escape shuts
    // it and puts the keyboard back on the button. On a wide screen the button is not drawn and
    // none of this is reached.
    document.querySelectorAll('.bar .burger, .admin-menu .admin-menu-button').forEach(function (button) {
        const bar = button.closest('.bar, .admin-menu');
        const setOpen = function (open) {
            bar.classList.toggle('is-open', open);
            button.setAttribute('aria-expanded', open ? 'true' : 'false');
        };

        button.addEventListener('click', function () {
            setOpen(!bar.classList.contains('is-open'));
        });

        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape' && bar.classList.contains('is-open')) {
                setOpen(false);
                button.focus();
            }
        });
    });

    // Cloudflare's "are you a person" check (the _FormGuard partial) is fetched the first time the
    // visitor touches a form that carries it, not with the page: fetched with the page it is the
    // heaviest thing on it, and most visitors never send a form. Each widget is drawn from its
    // own box's settings; a visitor who presses Send before it has finished gets the hint below.
    const turnstileBoxes = document.querySelectorAll('.cf-turnstile');
    let turnstileRequested = false;
    const loadTurnstile = function () {
        if (turnstileRequested || turnstileBoxes.length === 0) return;
        turnstileRequested = true;

        window.onTurnstileLoaded = function () {
            turnstileBoxes.forEach(function (box) {
                window.turnstile.render(box, {
                    sitekey: box.dataset.sitekey,
                    action: box.dataset.action,
                    theme: box.dataset.theme,
                    size: box.dataset.size,
                });
            });
        };

        const script = document.createElement('script');
        script.src = 'https://challenges.cloudflare.com/turnstile/v0/api.js?render=explicit&onload=onTurnstileLoaded';
        script.async = true;
        document.head.appendChild(script);
    };

    if (turnstileBoxes.length > 0) {
        ['pointerdown', 'focusin', 'input'].forEach(function (type) {
            document.addEventListener(type, function (event) {
                const form = event.target instanceof Element ? event.target.closest('form') : null;
                if (form && form.querySelector('.cf-turnstile')) loadTurnstile();
            }, { passive: true });
        });
    }

    // One click, one submission. A form that is being sent is marked, and until the next page
    // arrives a second submit of it is stopped: a double click on "Send" would otherwise save
    // an enquiry twice.
    document.addEventListener('submit', function (event) {
        // Read as attributes: form.method and form.target give a field of that name if there is one.
        const form = event.target;
        if (!(form instanceof HTMLFormElement)) return;
        if ((form.getAttribute('method') || 'get').toLowerCase() !== 'post') return;
        const target = form.getAttribute('target');
        if (form.hasAttribute('data-no-submit-lock') || (target && target !== '_self')) return;
        if (event.defaultPrevented) return;

        if (form.dataset.submitting) {
            event.preventDefault();
            return;
        }

        // A public form carries the "are you a person" check, which puts a token into the form
        // when it has finished. Sent without one, the form would only come back with an error,
        // so it is held here and the hint under the check is shown.
        const challenge = form.querySelector('.cf-turnstile');
        if (challenge) {
            const token = form.querySelector('[name="cf-turnstile-response"]');
            const hint = form.querySelector('.form-turnstile-hint');
            if (!token || !token.value) {
                event.preventDefault();
                loadTurnstile();
                if (hint) hint.hidden = false;
                challenge.scrollIntoView({ block: 'center' });
                return;
            }

            if (hint) hint.hidden = true;
        }

        form.dataset.submitting = 'true';
        form.querySelectorAll('button[type="submit"], input[type="submit"]').forEach(function (button) {
            button.classList.add('is-submitting');
            button.setAttribute('aria-busy', 'true');
        });
    });

    // A page brought back by the browser's Back button is shown as it was left, marked as
    // "being sent". The marks come off so the form can be sent again.
    window.addEventListener('pageshow', function (event) {
        if (!event.persisted) return;
        document.querySelectorAll('form[data-submitting]').forEach(function (form) {
            delete form.dataset.submitting;
            form.querySelectorAll('.is-submitting').forEach(function (button) {
                button.classList.remove('is-submitting');
                button.removeAttribute('aria-busy');
            });
        });
    });
})();
