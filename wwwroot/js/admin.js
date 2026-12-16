(function () {
    'use strict';

    // سايدبار الموبايل
    var burger = document.getElementById('admBurger');
    var side = document.getElementById('admSide');
    if (burger && side) {
        burger.addEventListener('click', function () { side.classList.toggle('is-open'); });
    }

    // تأكيد قبل الحذف
    document.querySelectorAll('form[data-confirm]').forEach(function (form) {
        form.addEventListener('submit', function (event) {
            if (!window.confirm(form.getAttribute('data-confirm'))) event.preventDefault();
        });
    });

    // معاينة الصورة فور اختيارها قبل الحفظ
    document.querySelectorAll('[data-image-input]').forEach(function (input) {
        var wrap = input.parentElement.querySelector('[data-preview]');
        var errorEl = input.parentElement.querySelector('[data-preview-error]');
        var urls = [];

        function clear() {
            urls.forEach(function (u) { URL.revokeObjectURL(u); });
            urls = [];
            if (wrap) { wrap.innerHTML = ''; wrap.hidden = true; }
            if (errorEl) { errorEl.textContent = ''; errorEl.hidden = true; }
        }

        input.addEventListener('change', function () {
            clear();
            var files = Array.prototype.slice.call(input.files || []);
            if (!files.length) return;

            var bad = files.filter(function (f) { return !f.type || f.type.indexOf('image/') !== 0; });
            if (bad.length) {
                if (errorEl) {
                    errorEl.textContent = bad.map(function (f) { return f.name; }).join(', ') + ' — الملف ده مش صورة / not an image';
                    errorEl.hidden = false;
                }
                input.value = '';
                return;
            }
            var tooBig = files.filter(function (f) { return f.size > 8 * 1024 * 1024; });
            if (tooBig.length) {
                if (errorEl) {
                    errorEl.textContent = 'الصورة أكبر من 8 ميجا / larger than 8 MB';
                    errorEl.hidden = false;
                }
                input.value = '';
                return;
            }

            files.forEach(function (file) {
                var url = URL.createObjectURL(file);
                urls.push(url);
                var img = document.createElement('img');
                img.src = url;
                img.alt = file.name;
                if (wrap) { wrap.appendChild(img); wrap.hidden = false; }
            });
        });
    });

    // صفوف المقاسات والألوان
    document.querySelectorAll('[data-repeat]').forEach(function (group) {
        var rows = group.querySelector('[data-repeat__rows]') || group.querySelector('.repeat__rows');
        var template = group.querySelector('template[data-template]');
        var addBtn = group.querySelector('[data-add-row]');
        if (!rows || !template || !addBtn) return;

        function nextIndex() {
            var count = rows.querySelectorAll('.repeat__row').length;
            return count;
        }

        addBtn.addEventListener('click', function () {
            var html = template.innerHTML.replace(/__i__/g, nextIndex());
            var holder = document.createElement('div');
            holder.innerHTML = html.trim();
            rows.appendChild(holder.firstElementChild);
        });

        group.addEventListener('click', function (event) {
            var btn = event.target.closest('[data-remove-row]');
            if (!btn) return;
            var row = btn.closest('.repeat__row');
            if (row) row.remove();
        });
    });
})();
