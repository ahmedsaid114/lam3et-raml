/* =========================================================
   لمعة رمل — Lam3et Raml · site behaviour
   كل الحركة بتقف لوحدها لو المستخدم مفعّل prefers-reduced-motion
   ========================================================= */
(function () {
    'use strict';

    var reduceMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    /* ---------- Preloader ----------
       بيتشال أول ما الصفحة تخلص تحميل فعليًا. مفيش وقت ثابت ومفيش تأخير مصطنع.
       لو الجافاسكريبت متعطل، الكلاس is-loading مش بيتضاف أصلًا فمفيش حاجة بتغطي الصفحة. */
    function initPreloader() {
        var pre = document.getElementById('preloader');
        if (!pre) return;
        var root = document.documentElement;
        if (!root.classList.contains('is-loading')) return;

        var finished = false;
        function finish() {
            if (finished) return;
            finished = true;
            pre.classList.add('is-done');
            root.classList.remove('is-loading');
            try { sessionStorage.setItem('lr-preloaded', '1'); } catch (e) { }
            window.setTimeout(function () {
                if (pre && pre.parentNode) pre.parentNode.removeChild(pre);
            }, 800);
        }

        if (document.readyState === 'complete') {
            window.requestAnimationFrame(finish);
        } else {
            window.addEventListener('load', finish, { once: true });
            // شبكة أمان: لو حاجة في الصفحة علّقت التحميل أكتر من 8 ثواني، منسيبش الشاشة مقفولة
            window.setTimeout(finish, 8000);
        }
    }

    /* ---------- Theme ---------- */
    function initTheme() {
        var root = document.documentElement;
        var dots = document.querySelectorAll('[data-theme-set]');
        function paint(theme) {
            root.setAttribute('data-theme', theme);
            dots.forEach(function (dot) {
                dot.classList.toggle('is-on', dot.getAttribute('data-theme-set') === theme);
            });
        }
        var saved = null;
        try { saved = localStorage.getItem('lr-theme'); } catch (e) { }
        paint(saved || root.getAttribute('data-theme') || 'ocean');

        dots.forEach(function (dot) {
            dot.addEventListener('click', function () {
                var theme = dot.getAttribute('data-theme-set');
                paint(theme);
                try { localStorage.setItem('lr-theme', theme); } catch (e) { }
            });
        });
    }

    /* ---------- Mobile nav ---------- */
    function initNav() {
        var toggle = document.getElementById('navToggle');
        var nav = document.getElementById('primaryNav');
        if (!toggle || !nav) return;
        toggle.addEventListener('click', function () {
            var open = nav.classList.toggle('is-open');
            toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
        });
        nav.addEventListener('click', function (event) {
            if (event.target.tagName === 'A') {
                nav.classList.remove('is-open');
                toggle.setAttribute('aria-expanded', 'false');
            }
        });
    }

    /* ---------- Sticky header ---------- */
    function initHeader() {
        var head = document.getElementById('siteHead');
        if (!head) return;
        var onScroll = function () {
            head.classList.toggle('is-stuck', window.scrollY > 12);
        };
        onScroll();
        window.addEventListener('scroll', onScroll, { passive: true });
    }

    /* ---------- Hero slider ---------- */
    function initSlider() {
        var root = document.querySelector('[data-slider]');
        if (!root) return;
        var slides = Array.prototype.slice.call(root.querySelectorAll('[data-slide]'));
        if (slides.length < 2) {
            var dotsOnly = root.querySelector('[data-slide-dots]');
            if (dotsOnly) dotsOnly.style.display = 'none';
            return;
        }
        var dotsWrap = root.querySelector('[data-slide-dots]');
        var prev = root.querySelector('[data-slide-prev]');
        var next = root.querySelector('[data-slide-next]');
        var index = 0;
        var timer = null;
        var delay = parseInt(root.getAttribute('data-autoplay') || '6500', 10);

        var dots = slides.map(function (_, i) {
            var dot = document.createElement('button');
            dot.type = 'button';
            dot.setAttribute('role', 'tab');
            dot.setAttribute('aria-label', String(i + 1));
            dot.addEventListener('click', function () { go(i, true); });
            if (dotsWrap) dotsWrap.appendChild(dot);
            return dot;
        });

        function go(i, userAction) {
            index = (i + slides.length) % slides.length;
            slides.forEach(function (slide, n) {
                var active = n === index;
                slide.classList.toggle('is-active', active);
                slide.setAttribute('aria-hidden', active ? 'false' : 'true');
            });
            dots.forEach(function (dot, n) { dot.classList.toggle('is-on', n === index); });
            if (userAction) restart();
        }

        function start() {
            if (reduceMotion) return;
            stop();
            timer = window.setInterval(function () { go(index + 1); }, delay);
        }
        function stop() {
            if (timer) { window.clearInterval(timer); timer = null; }
        }
        function restart() { stop(); start(); }

        if (prev) prev.addEventListener('click', function () { go(index - 1, true); });
        if (next) next.addEventListener('click', function () { go(index + 1, true); });

        root.addEventListener('mouseenter', stop);
        root.addEventListener('mouseleave', start);
        root.addEventListener('focusin', stop);
        root.addEventListener('focusout', start);

        root.addEventListener('keydown', function (event) {
            if (event.key === 'ArrowRight') go(index + (document.documentElement.dir === 'rtl' ? -1 : 1), true);
            if (event.key === 'ArrowLeft') go(index + (document.documentElement.dir === 'rtl' ? 1 : -1), true);
        });

        // سحب بالإصبع على الموبايل
        var startX = null;
        root.addEventListener('touchstart', function (e) {
            startX = e.touches[0].clientX;
            stop();
        }, { passive: true });
        root.addEventListener('touchend', function (e) {
            if (startX === null) return;
            var delta = e.changedTouches[0].clientX - startX;
            if (Math.abs(delta) > 45) {
                var rtl = document.documentElement.dir === 'rtl';
                var forward = rtl ? delta > 0 : delta < 0;
                go(index + (forward ? 1 : -1), true);
            }
            startX = null;
            start();
        }, { passive: true });

        go(0);
        start();
    }

    /* ---------- Scroll reveals ---------- */
    function initReveal() {
        var items = document.querySelectorAll('.reveal');
        if (!items.length) return;
        if (reduceMotion || !('IntersectionObserver' in window)) {
            items.forEach(function (item) { item.classList.add('is-in'); });
            return;
        }
        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add('is-in');
                    observer.unobserve(entry.target);
                }
            });
        }, { rootMargin: '0px 0px -8% 0px', threshold: 0.12 });
        items.forEach(function (item) { observer.observe(item); });
    }

    /* ---------- 3D tilt + sheen on cards ---------- */
    function initTilt() {
        if (reduceMotion) return;
        if (window.matchMedia('(hover: none)').matches) return;

        document.querySelectorAll('[data-tilt]').forEach(function (card) {
            var raf = null;
            function move(event) {
                if (raf) return;
                raf = window.requestAnimationFrame(function () {
                    var rect = card.getBoundingClientRect();
                    var px = (event.clientX - rect.left) / rect.width;
                    var py = (event.clientY - rect.top) / rect.height;
                    var max = 6;
                    card.style.transform =
                        'perspective(900px) rotateX(' + ((0.5 - py) * max).toFixed(2) + 'deg) rotateY(' +
                        ((px - 0.5) * max * (document.documentElement.dir === 'rtl' ? -1 : 1)).toFixed(2) + 'deg) translateY(-4px)';
                    card.style.setProperty('--mx', (px * 100).toFixed(1) + '%');
                    card.style.setProperty('--my', (py * 100).toFixed(1) + '%');
                    raf = null;
                });
            }
            card.addEventListener('mousemove', move);
            card.addEventListener('mouseleave', function () {
                card.style.transform = '';
            });
        });
    }

    /* ---------- Product customizer ---------- */
    function initCustomizer() {
        var form = document.querySelector('[data-customizer]');
        if (!form) return;
        var depositPercent = parseFloat(form.getAttribute('data-deposit') || '50');
        var addonPrice = parseFloat(form.getAttribute('data-addon') || '0');
        var totalEl = form.querySelector('[data-total]');
        var depositEl = form.querySelector('[data-deposit]');
        var addon = form.querySelector('[data-addon-toggle]');
        var currency = (document.documentElement.lang === 'ar') ? ' ج.م' : ' EGP';

        function price() {
            var checked = form.querySelector('input[name="sizeId"]:checked') || form.querySelector('input[name="sizeId"]');
            var base = checked ? parseFloat(checked.getAttribute('data-price') || '0') : 0;
            if (addon && addon.checked) base += addonPrice;
            return base;
        }

        function render() {
            var value = price();
            if (totalEl) totalEl.textContent = Math.round(value).toLocaleString('en-US') + currency;
            if (depositEl) depositEl.textContent = Math.round(value * depositPercent / 100).toLocaleString('en-US') + currency;
        }

        form.addEventListener('change', render);
        render();

        form.addEventListener('submit', function () {
            var button = form.querySelector('[data-add-btn]');
            if (!button) return;
            button.classList.add('is-pressed');
            window.setTimeout(function () { button.classList.remove('is-pressed'); }, 400);
        });
    }

    /* ---------- Product gallery ---------- */
    function initGallery() {
        var main = document.getElementById('pdpMain');
        if (!main) return;
        document.querySelectorAll('[data-thumb]').forEach(function (thumb) {
            thumb.addEventListener('click', function () {
                var src = thumb.getAttribute('data-src');
                if (!src) return;
                main.style.opacity = '0';
                window.setTimeout(function () {
                    main.src = src;
                    main.style.opacity = '1';
                }, reduceMotion ? 0 : 160);
                document.querySelectorAll('[data-thumb]').forEach(function (t) { t.classList.remove('is-on'); });
                thumb.classList.add('is-on');
            });
        });
        var first = document.querySelector('[data-thumb]');
        if (first) first.classList.add('is-on');
    }

    /* ---------- Accordion: one open at a time ---------- */
    function initAccordion() {
        document.querySelectorAll('[data-accordion]').forEach(function (group) {
            var items = group.querySelectorAll('details');
            items.forEach(function (item) {
                item.addEventListener('toggle', function () {
                    if (!item.open) return;
                    items.forEach(function (other) {
                        if (other !== item) other.open = false;
                    });
                });
            });
        });
    }

    /* ---------- Cart badge bump ---------- */
    function initCartBadge() {
        var link = document.querySelector('.cart-link');
        var count = document.getElementById('cartCount');
        if (!link || !count) return;
        var current = parseInt(count.textContent || '0', 10) || 0;
        if (current > 0) link.classList.add('has-items');
        link.addEventListener('click', function () {
            link.classList.add('is-bumped');
            window.setTimeout(function () { link.classList.remove('is-bumped'); }, 420);
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        initPreloader();
        initTheme();
        initNav();
        initHeader();
        initSlider();
        initReveal();
        initTilt();
        initCustomizer();
        initGallery();
        initAccordion();
        initCartBadge();
    });
})();
