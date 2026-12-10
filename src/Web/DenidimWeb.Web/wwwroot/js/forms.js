// Checks a form in the browser before it is sent, by the rules the server checks it by. The
// rules are not written here: they are read from the data-val attributes ASP.NET writes from
// the input model, so a rule changed there changes here by itself. The server's check is the
// one that counts; this one only saves a visitor the wait. Plain JavaScript, no library.
(function () {
    'use strict';

    // What a field holds. Of a group of round boxes, the one that is chosen: ASP.NET writes
    // the rules on the first box of a group only, and that box always has a value of its own,
    // so read alone it would never count as empty.
    const valueOf = function (form, field) {
        if (field.type !== 'radio') return field.value;

        const chosen = form.querySelector('input[type="radio"][name="' + field.name + '"]:checked');
        return chosen ? chosen.value : '';
    };

    // The rules ASP.NET writes, in the order the server finds them: is it there, is it too
    // long or too short, has it the right shape, is it the same as the field it repeats. A
    // field that may stay empty is checked only when filled.
    const messageFor = function (form, field) {
        const value = valueOf(form, field);
        const data = field.dataset;

        if (value.trim() === '') return data.valRequired || '';

        const max = data.valMaxlengthMax || data.valLengthMax;
        if (max && value.length > Number(max)) return data.valMaxlength || data.valLength;

        const min = data.valMinlengthMin || data.valLengthMin;
        if (min && value.length < Number(min)) return data.valMinlength || data.valLength;

        if (data.valRegexPattern) {
            // The whole value has to match, as on the server.
            const match = new RegExp(data.valRegexPattern).exec(value);
            if (!match || match.index !== 0 || match[0].length !== value.length) return data.valRegex;
        }

        if (data.valEqualtoOther) {
            // ASP.NET names the other field as "*.Name", where "*." stands for the start this
            // field's own name has: "Form." in "Form.ConfirmPassword".
            const start = field.name.substring(0, field.name.lastIndexOf('.') + 1);
            const other = form.querySelector('[name="' + data.valEqualtoOther.replace('*.', start) + '"]');
            if (other && other.value !== value) return data.valEqualto;
        }

        return '';
    };

    // Writes the message under the field (FieldStateTagHelper gave it its id) and marks the
    // field for a screen reader. True when the field is right.
    const check = function (form, field) {
        const message = messageFor(form, field);
        const slot = form.querySelector('[data-valmsg-for="' + field.name + '"]');
        if (slot) slot.textContent = message;

        if (message) field.setAttribute('aria-invalid', 'true');
        else field.removeAttribute('aria-invalid');

        return !message;
    };

    // The field with rules an event came from, or null. Of a group of round boxes, the first
    // box carries the rules of the whole group.
    const ruled = function (form, element) {
        if (!element.matches) return null;
        if (element.type === 'radio') {
            return form.querySelector('input[type="radio"][name="' + element.name + '"][data-val="true"]');
        }

        return element.matches('[data-val="true"]') ? element : null;
    };

    document.querySelectorAll('form').forEach(function (form) {
        if (form.querySelectorAll('[data-val="true"]').length === 0) return;

        // The fields with rules that are on the screen. Looked for each time, not kept from
        // the start, because a script may put a field in or take it out. A field the page
        // hides is not checked here: the visitor could not see the message, and the server
        // still checks what it needs.
        const fieldsOf = function () {
            return Array.prototype.slice.call(form.querySelectorAll('[data-val="true"]'))
                .filter(function (field) { return field.getClientRects().length > 0; });
        };

        // Wrong: nothing is sent, and the cursor goes to the first wrong field. This runs
        // before site.js, which then leaves a form that was stopped alone.
        form.addEventListener('submit', function (event) {
            const wrong = fieldsOf().filter(function (field) { return !check(form, field); });
            if (wrong.length > 0) {
                event.preventDefault();
                wrong[0].focus();
            }
        });

        // Listened for on the form rather than on each field, so that a field put in later is
        // checked too. A field found wrong is checked again as it is put right, so the message
        // goes the moment it is right.
        form.addEventListener('input', function (event) {
            const field = ruled(form, event.target);
            if (field && field.getAttribute('aria-invalid') === 'true') check(form, field);
        });

        // A field left with something in it is checked then, not only when the form is sent.
        // A group of round boxes found wrong is put right by choosing any one of them.
        form.addEventListener('change', function (event) {
            const field = ruled(form, event.target);
            if (field && (field.type === 'radio' || field.value.trim() !== '')) check(form, field);
        });

        // A form the server sent back wrong opens with the cursor in its first wrong field.
        const first = form.querySelector('[aria-invalid="true"]');
        if (first) first.focus();
    });
})();
