// Motion (css/components/motion.css). Things arrive once, when they are scrolled to: a part
// of a page fades up, and a drawing plots itself line by line, left to right. Plain
// JavaScript, no library.
//
// All of it is an extra. A visitor who asked the system for less motion gets none, and if
// this file never arrives the page is simply there.
(function () {
    'use strict';

    const drawings = document.querySelectorAll('.draw');

    // A drawing waits out of sight for this script (motion.css). Whatever happens below, it is
    // let out.
    const release = function () {
        drawings.forEach(function (svg) {
            svg.classList.add('ready');
        });
    };

    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches || !('IntersectionObserver' in window)) {
        release();
        return;
    }

    // The parts that fade up, and the parts that are only told they have been seen (their own
    // rules in motion.css do the rest).
    const reveal = '.block > li, .head, .group, .rows > li, .part > .fine, .steps > li, .walk > figure, .scope-in > li, .scope-out, .ladder > li, .works > .ex, .does > li, .yours > li, .needs > li, .cost-box, .call, .foot';
    const flag = '.steps, .draw';

    // The speed is set once, in motion.css, and read when the work starts.
    let slow = 1;

    // A drawing is measured: where each part stands from left to right, and how long each
    // line is.
    const measure = function (svg) {
        // The drawn steps of an example plot one after another, not all at once: each waits
        // for the ones before it.
        const step = svg.closest('.walk > figure');
        const wait = step ? Array.from(step.parentElement.children).indexOf(step) * 350 : 0;

        const parts = Array.from(svg.querySelectorAll('path, rect, circle, text'))
            .map(function (el) {
                const box = el.getBBox();

                // A dashed line keeps its own dashes, so it fades in like a filled block:
                // drawing it as one long dash would wipe them out.
                const isLine = el.tagName !== 'text'
                    && getComputedStyle(el).stroke !== 'none'
                    && !el.hasAttribute('stroke-dasharray');

                return {
                    el: el,
                    x: box.x + box.width / 2,
                    length: isLine ? el.getTotalLength() : 0,
                    isLine: isLine
                };
            })
            .sort(function (a, b) {
                return a.x - b.x;
            });

        return { wait: wait, parts: parts };
    };

    // A drawing is made ready: every line gets its own length as a dash, pushed fully out of
    // sight, and a moment to start that depends on how far to the right it is.
    const prepare = function (drawing) {
        drawing.parts.forEach(function (part, n) {
            const el = part.el;

            // The orange parts, a price and the numbered pins land last.
            const isLate = el.matches('.accent, .sum, .pin *');
            const delay = Math.round((drawing.wait + (n / drawing.parts.length) * 1100 + (isLate ? 700 : 0)) * slow);
            el.style.setProperty('--d', delay + 'ms');

            if (part.isLine) {
                el.style.strokeDasharray = part.length;
                el.style.strokeDashoffset = part.length;
                el.classList.add('ln');
            } else {
                el.classList.add('pop');
            }
        });
    };

    const plot = function (svg) {
        svg.querySelectorAll('.ln').forEach(function (el) {
            el.style.strokeDashoffset = 0;
        });
    };

    const seen = new IntersectionObserver(function (entries) {
        const arrived = entries
            .filter(function (entry) {
                return entry.isIntersecting;
            })
            .map(function (entry) {
                return entry.target;
            });

        arrived.forEach(function (el) {
            seen.unobserve(el);
            el.classList.add('seen');

            if (el.matches('.draw')) plot(el);
        });

        // Once it has arrived, the part gets its own transitions back (a hover, for one). How
        // long each one waits is read after all of them are marked, not one by one.
        arrived.forEach(function (el) {
            if (!el.classList.contains('rv')) return;

            const delay = parseFloat(getComputedStyle(el).transitionDelay) * 1000;
            setTimeout(function () {
                el.classList.remove('rv');
            }, delay + 800 * slow);
        });
    }, { threshold: 0.15 });

    // The work. Everything it reads from the page is read first, and every change comes
    // after. A reading taken after a change makes the browser work the whole page out again
    // on the spot; inside a loop that is once for every part, and on a phone the page then
    // answers a tap late.
    const start = function () {
        try {
            const root = document.documentElement;
            slow = parseFloat(getComputedStyle(root).getPropertyValue('--motion-slow')) || 1;

            // What is on the screen when the page opens stays as it is. Hiding it, only to
            // bring it back, would make the first screen blink.
            const screenBottom = window.innerHeight;
            const below = Array.from(document.querySelectorAll(reveal)).filter(function (el) {
                return el.getBoundingClientRect().top >= screenBottom;
            });

            const measured = Array.from(drawings).map(measure);

            // From here on the page is only changed.
            root.classList.add('motion-on');
            measured.forEach(prepare);

            below.forEach(function (el) {
                const group = Array.from(el.parentElement.children).filter(function (child) {
                    return child.matches(reveal);
                });
                el.style.setProperty('--i', group.indexOf(el));
                el.classList.add('rv');
                seen.observe(el);
            });

            document.querySelectorAll(flag).forEach(function (el) {
                seen.observe(el);
            });
        } finally {
            release();
        }
    };

    // The work waits until the page has been drawn once. By then the browser has laid the
    // page out for its own use, and reading where a part stands costs nothing. Any sooner, the
    // first reading would make the browser lay the whole page out inside this script, before
    // anything is on the screen. Nothing is lost by waiting: what is hidden here is below the
    // first screen. requestAnimationFrame runs just before a frame is drawn, and a timer set
    // inside it just after.
    requestAnimationFrame(function () {
        setTimeout(start, 0);
    });
})();
