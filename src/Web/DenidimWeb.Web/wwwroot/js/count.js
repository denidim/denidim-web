// The site's count of what its visitors do (CountController): a visit, a form opened, the phone
// number or the email address tapped. Each is one word sent to the site itself, once for each
// page shown. Nothing is written in the visitor's browser and nothing kept there is read, and
// the word says nothing about who they are. A browser that asked not to be counted is not sent
// this file (CountScriptViewComponent). Plain JavaScript, no library.
//
// A visit and an opened form are sent only after the first scroll, tap, key or mouse move: a
// program that reads pages does none of those. A visit is a page reached from outside the site,
// so the pages a visitor goes on to are not counted again, and neither is a page shown again by
// Reload or Back.
(function () {
    'use strict';

    // The address to send to, from the script's own tag.
    const script = document.currentScript;
    const address = script ? script.dataset.count : null;
    if (!address) return;

    const sent = new Set();
    const count = function (what) {
        if (sent.has(what)) return;
        sent.add(what);
        try {
            const body = new URLSearchParams({ what: what });
            if (!navigator.sendBeacon || !navigator.sendBeacon(address, body)) {
                fetch(address, { method: 'POST', body: body, keepalive: true }).catch(function () { });
            }
        } catch (error) {
            // The count is the site's business and never the visitor's problem.
        }
    };

    // The page before this one, when it was a page of this site.
    const ownPageBefore = function () {
        if (!document.referrer) return null;
        try {
            const before = new URL(document.referrer);
            return before.host === location.host ? before.pathname.toLowerCase() : null;
        } catch (error) {
            return null;
        }
    };

    const navigation = performance.getEntriesByType ? performance.getEntriesByType('navigation')[0] : null;
    const shownAfresh = !navigation || navigation.type === 'navigate';
    const before = ownPageBefore();
    const here = location.pathname.toLowerCase();

    // A form names itself (data-count-form). Sent back with a message, or answered with the
    // thanks, its page follows itself, and that is the same opening, not a second one.
    const form = document.querySelector('form[data-count-form]');
    const formOpened = shownAfresh && form && before !== here ? form.dataset.countForm : null;
    const isVisit = shownAfresh && before === null;

    if (isVisit || formOpened) {
        const signsOfLife = ['scroll', 'pointerdown', 'keydown', 'touchstart', 'mousemove'];
        const onSignOfLife = function () {
            signsOfLife.forEach(function (sign) {
                window.removeEventListener(sign, onSignOfLife, true);
            });
            if (isVisit) count('visit');
            if (formOpened) count(formOpened);
        };

        signsOfLife.forEach(function (sign) {
            window.addEventListener(sign, onSignOfLife, { capture: true, passive: true });
        });
    }

    // The phone number and the email address are known by where their links go, so every such
    // link on every page is counted with nothing added to the pages.
    document.addEventListener('click', function (event) {
        if (!(event.target instanceof Element)) return;
        const link = event.target.closest('a[href]');
        if (!link) return;
        const goesTo = link.getAttribute('href').toLowerCase();
        if (goesTo.startsWith('tel:')) count('call');
        else if (goesTo.startsWith('mailto:')) count('email');
    }, true);
})();
