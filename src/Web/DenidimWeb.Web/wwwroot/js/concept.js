// The drawing of a homepage beside the form that asks for a free homepage concept
// (_ConceptDrawing.cshtml). Loaded by that page alone.
//
// Two lines of the drawing are words. Each shows what the visitor types into the field that
// names it (data-writes): the business's name in the drawn header, and what it does under it.
// A line keeps its own words until something is typed, and gets them back when its field is
// emptied. What is typed is written as text, never as HTML, and an answer longer than the
// drawn header holds (data-longest) is cut short. A small caret stands after the line that is
// being typed.
//
// The drawing stands with its own words when the page opens and asks no script. The one thing
// done before the visitor types is to write in what already stands in a field: a form that came
// back wrong, or one the browser filled in again on the way back to the page.
(function () {
    'use strict';

    const caret = document.getElementById('concept-drawing-caret');
    const fields = document.querySelectorAll('[data-writes]');
    if (!caret || fields.length === 0) return;

    // The sign that marks an answer cut short, by its number.
    const cut = String.fromCharCode(8230);

    // Each line's own words, read once, before anything is written over them.
    const own = new Map();
    fields.forEach(function (field) {
        const line = document.getElementById(field.dataset.writes);
        if (line) own.set(field, { line: line, words: line.textContent });
    });

    const write = function (field) {
        const part = own.get(field);
        const typed = field.value.trim();
        const longest = Number(part.line.dataset.longest);

        part.line.textContent = typed === ''
            ? part.words
            : (typed.length > longest ? typed.slice(0, longest - 1).trimEnd() + cut : typed);
        part.line.classList.toggle('is-typed', typed !== '');
        return part.line;
    };

    // The caret is placed after the line's words, or before its own words while it is empty.
    // The line is measured after it was written, once for each key the visitor presses.
    const point = function (field) {
        const box = write(field).getBBox();
        caret.setAttribute('x', box.x + (field.value.trim() === '' ? 0 : box.width + 2.5));
        caret.setAttribute('y', box.y + 1);
        caret.setAttribute('height', Math.max(box.height - 2, 1));
        caret.classList.add('is-on');
    };

    own.forEach(function (part, field) {
        if (field.value.trim() !== '') write(field);
        field.addEventListener('input', function () { point(field); });
        field.addEventListener('focus', function () { point(field); });
        field.addEventListener('blur', function () { caret.classList.remove('is-on'); });
    });
})();
