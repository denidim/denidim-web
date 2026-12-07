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

    const root = document.documentElement;
    root.classList.add('motion-on');

    // The speed is set once, in motion.css.
    const slow = parseFloat(getComputedStyle(root).getPropertyValue('--motion-slow')) || 1;

    // The parts that fade up, and the parts that are only told they have been seen (their own
    // rules in motion.css do the rest).
    const reveal = '.block > li, .head, .group, .rows > li, .part > .fine, .steps > li, .walk > figure, .scope-in > li, .scope-out, .ladder > li, .works > .ex, .does > li, .yours > li, .needs > li, .cost-box, .call, .foot';
    const flag = '.steps, .draw';

    // A drawing is made ready: every line gets its own length as a dash, pushed fully out of
    // sight, and a moment to start that depends on how far to the right it is.
    const prepare = function (svg) {
        // The drawn steps of an example plot one after another, not all at once: each waits
        // for the ones before it.
        const step = svg.closest('.walk > figure');
        const wait = step ? Array.from(step.parentElement.children).indexOf(step) * 350 : 0;

        const parts = Array.from(svg.querySelectorAll('path, rect, circle, text'))
            .map(function (el) {
                const box = el.getBBox();
                return { el: el, x: box.x + box.width / 2 };
            })
            .sort(function (a, b) {
                return a.x - b.x;
            });

        parts.forEach(function (part, n) {
            const el = part.el;
            // A dashed line keeps its own dashes, so it fades in like a filled block: drawing it
            // as one long dash would wipe them out.
            const isLine = el.tagName !== 'text'
                && getComputedStyle(el).stroke !== 'none'
                && !el.hasAttribute('stroke-dasharray');

            // The orange parts, a price and the numbered pins land last.
            const isLate = el.matches('.accent, .sum, .pin *');
            const delay = Math.round((wait + (n / parts.length) * 1100 + (isLate ? 700 : 0)) * slow);
            el.style.setProperty('--d', delay + 'ms');

            if (isLine) {
                const length = el.getTotalLength();
                el.style.strokeDasharray = length;
                el.style.strokeDashoffset = length;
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
        entries.forEach(function (entry) {
            if (!entry.isIntersecting) return;

            const el = entry.target;
            seen.unobserve(el);
            el.classList.add('seen');

            if (el.matches('.draw')) plot(el);

            // Once it has arrived, the part gets its own transitions back (a hover, for one).
            if (el.classList.contains('rv')) {
                const delay = parseFloat(getComputedStyle(el).transitionDelay) * 1000;
                setTimeout(function () {
                    el.classList.remove('rv');
                }, delay + 800 * slow);
            }
        });
    }, { threshold: 0.15 });

    try {
        drawings.forEach(prepare);
    } finally {
        release();
    }

    // What is already on the screen when the page opens stays as it is. Hiding it now, only
    // to bring it back, would make the first screen blink and wait for this script.
    const screenBottom = window.innerHeight;

    document.querySelectorAll(reveal).forEach(function (el) {
        if (el.getBoundingClientRect().top < screenBottom) return;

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
})();
