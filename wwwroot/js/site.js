// Đồng hồ ở trang chủ chạy theo giờ máy người dùng
const rot = (id, deg) => { const el = document.getElementById(id); if (el) el.setAttribute('transform', 'rotate(' + deg + ' 100 100)'); };
function tick() {
    const d = new Date(), s = d.getSeconds(), m = d.getMinutes() + s / 60, h = (d.getHours() % 12) + m / 60;
    rot('hr', h * 30); rot('mn', m * 6); rot('sc', s * 6);
    const t = document.getElementById('digital');
    if (t) t.textContent = d.toLocaleTimeString('vi-VN');
}
tick(); setInterval(tick, 1000);

// Hiệu ứng: mục hiện dần khi cuộn tới, ảnh sản phẩm mờ dần khi tải xong
(function () {
    if (matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    document.querySelectorAll('.product-thumb img').forEach(function (img) {
        if (img.complete) return;
        img.classList.add('img-wait');
        var done = function () { img.classList.remove('img-wait'); };
        img.addEventListener('load', done);
        img.addEventListener('error', done);
    });

    if (!('IntersectionObserver' in window)) return;
    var targets = [];
    document.querySelectorAll('.product-card, .brand-tile').forEach(function (e) { targets.push(e.closest('.col') || e); });
    document.querySelectorAll('main h2, #gioi-thieu .col').forEach(function (e) { targets.push(e); });

    var io = new IntersectionObserver(function (entries) {
        entries.forEach(function (en) {
            if (!en.isIntersecting) return;
            var el = en.target;
            io.unobserve(el);
            el.classList.add('in');
            // gỡ class sau khi xong để hiệu ứng rê chuột của thẻ hoạt động lại
            setTimeout(function () { el.classList.remove('reveal', 'in'); el.style.transitionDelay = ''; }, 1000);
        });
    }, { threshold: 0.12 });

    targets.forEach(function (el) {
        var i = Array.prototype.indexOf.call(el.parentElement.children, el);
        el.style.transitionDelay = (i % 4) * 70 + 'ms';   // các thẻ trong cùng hàng hiện lệch nhau một chút
        el.classList.add('reveal');
        io.observe(el);
    });
})();

// Trình duyệt chưa có View Transitions (vd Firefox): mờ trang cũ trước khi chuyển trang
(function () {
    if ('CSSViewTransitionRule' in window || matchMedia('(prefers-reduced-motion: reduce)').matches) return;
    document.addEventListener('click', function (e) {
        var a = e.target.closest('a[href]');
        if (!a || e.defaultPrevented || e.button || e.ctrlKey || e.metaKey || e.shiftKey || a.target ||
            a.hasAttribute('download') || a.origin !== location.origin ||
            (a.pathname === location.pathname && a.search === location.search)) return;
        e.preventDefault();
        document.body.classList.add('leaving');
        setTimeout(function () { location.href = a.href; }, 180);
    });
    addEventListener('pageshow', function () { document.body.classList.remove('leaving'); });   // bấm Back không bị trắng trang
})();

// Trang chi tiết: bấm ảnh nhỏ thì đổi ảnh lớn
function pick(img) {
    document.getElementById('main-img').src = img.src;
    document.querySelectorAll('.thumb').forEach(function (t) { t.classList.toggle('active', t === img); });
}

// Xem nhanh: bấm nút trên thẻ -> thanh trượt bên phải, nạp nội dung từ /Shop/QuickView/{id}
document.addEventListener('click', function (e) {
    var b = e.target.closest('[data-quickview]');
    if (!b) return;
    var el = document.getElementById('quickView'), body = el.querySelector('.offcanvas-body');
    body.innerHTML = '<div class="text-center py-5"><div class="spinner-border text-primary" role="status"></div></div>';
    bootstrap.Offcanvas.getOrCreateInstance(el).show();
    fetch(b.dataset.quickview)
        .then(function (r) { return r.ok ? r.text() : Promise.reject(); })
        .then(function (html) { body.innerHTML = html; })
        .catch(function () { body.innerHTML = '<p class="text-danger">Không tải được thông tin sản phẩm. Hãy thử lại.</p>'; });
});

// Ô tìm kiếm trên menu: gõ từ 2 ký tự thì hiện danh sách đồng hồ gợi ý (kèm hình mini), không cần bấm Enter
(function () {
    var form = document.querySelector('form[data-goiy]');
    if (!form) return;
    var input = form.querySelector('input[name=tuKhoa]');
    var box = document.createElement('div');
    box.className = 'list-group position-absolute shadow mt-1 d-none';
    box.style.cssText = 'top:100%;left:0;width:22rem;max-width:90vw;z-index:1050';
    form.classList.add('position-relative');
    form.appendChild(box);
    input.autocomplete = 'off';
    var timer, seq = 0;
    function hide() { box.classList.add('d-none'); }
    input.addEventListener('input', function () {
        clearTimeout(timer);
        var q = input.value.trim();
        if (q.length < 2) { hide(); return; }
        timer = setTimeout(function () {
            var n = ++seq;
            fetch(form.dataset.goiy + '?q=' + encodeURIComponent(q))
                .then(function (r) { return r.json(); })
                .then(function (items) {
                    if (n !== seq) return;               // bỏ kết quả của lần gõ cũ
                    box.textContent = '';
                    if (!items.length) { hide(); return; }
                    items.forEach(function (d) {         // dùng textContent: tên sản phẩm không chèn được HTML
                        var a = document.createElement('a');
                        a.href = d.url;
                        a.className = 'list-group-item list-group-item-action d-flex align-items-center gap-2';
                        var img = document.createElement('img');
                        img.src = d.anh; img.alt = ''; img.width = 48; img.height = 48;
                        img.className = 'rounded object-fit-cover bg-body-secondary flex-shrink-0';
                        var t = document.createElement('div'); t.className = 'small lh-sm';
                        var b = document.createElement('b'); b.textContent = d.ten;
                        var s = document.createElement('div'); s.className = 'text-body-secondary'; s.textContent = d.hang + ' · ' + d.gia;
                        t.append(b, s); a.append(img, t); box.appendChild(a);
                    });
                    box.classList.remove('d-none');
                })
                .catch(hide);
        }, 200);
    });
    input.addEventListener('keydown', function (e) { if (e.key === 'Escape') hide(); });
    document.addEventListener('click', function (e) { if (!form.contains(e.target)) hide(); });
})();

// So sánh: tick tối đa 3 mẫu (lưu trong localStorage), thanh nổi ở đáy trang dẫn tới /Shop/SoSanh
(function () {
    var KEY = 'chrono.compare', bar = document.getElementById('compareBar');
    if (!bar) return;
    function get() { try { return JSON.parse(localStorage.getItem(KEY) || '[]'); } catch (e) { return []; } }
    function set(a) { try { localStorage.setItem(KEY, JSON.stringify(a)); } catch (e) { } render(); }
    function render() {
        var a = get();
        bar.classList.toggle('d-none', a.length === 0);
        bar.classList.toggle('d-flex', a.length > 0);
        bar.querySelector('[data-count]').textContent = a.length;
        var go = bar.querySelector('a');
        go.href = bar.dataset.url + '?' + a.map(function (id) { return 'id=' + id; }).join('&');
        go.classList.toggle('disabled', a.length < 2);
        document.querySelectorAll('[data-compare]').forEach(function (c) { c.checked = a.indexOf(c.dataset.compare) >= 0; });
    }
    document.addEventListener('change', function (e) {
        var c = e.target.closest('[data-compare]');
        if (!c) return;
        var a = get(), id = c.dataset.compare;
        if (c.checked) {
            if (a.length >= 3 && a.indexOf(id) < 0) { c.checked = false; alert('Chỉ so sánh tối đa 3 đồng hồ.'); return; }
            if (a.indexOf(id) < 0) a.push(id);
        } else a = a.filter(function (x) { return x !== id; });
        set(a);
    });
    bar.querySelector('button').addEventListener('click', function () { set([]); });
    addEventListener('pageshow', render);
    render();
})();

// Thông báo (toast) tự hiện rồi tự tắt
document.querySelectorAll('.toast').forEach(function (t) { bootstrap.Toast.getOrCreateInstance(t, { delay: 4500 }).show(); });

// Trang chi tiết: rê chuột lên ảnh thì phóng to theo vị trí chuột (chỉ máy có chuột)
(function () {
    var box = document.querySelector('.zoom-box');
    if (!box || !matchMedia('(hover: hover)').matches) return;
    box.addEventListener('mousemove', function (e) {
        var r = box.getBoundingClientRect();
        box.style.setProperty('--zx', ((e.clientX - r.left) / r.width * 100) + '%');
        box.style.setProperty('--zy', ((e.clientY - r.top) / r.height * 100) + '%');
    });
})();

// Link #danh-gia (sau khi gửi đánh giá, hoặc bấm số sao) -> mở tab Đánh giá
(function () {
    function open() {
        if (location.hash !== '#danh-gia') return;
        var b = document.querySelector('[data-bs-target="#tab-danhgia"]');
        if (b) bootstrap.Tab.getOrCreateInstance(b).show();
    }
    open();
    addEventListener('hashchange', open);
})();

// Thêm vào giỏ hàng bằng AJAX: không reload trang, giữ nguyên vị trí cuộn, cập nhật số giỏ + hiện Toast
document.addEventListener('submit', function (e) {
    var form = e.target.closest('form[action*="/Cart/Add"]');
    if (!form) return;
    e.preventDefault();

    fetch(form.action, {
        method: 'POST',
        body: new FormData(form),
        headers: { 'X-Requested-With': 'XMLHttpRequest' }
    })
    .then(function (r) { return r.ok ? r.json() : Promise.reject(); })
    .then(function (res) {
        var badge = document.getElementById('cart-badge');
        if (badge) {
            badge.textContent = res.count;
            badge.classList.toggle('d-none', res.count <= 0);
        }
        var text = res.err || res.msg;
        if (!text) return;

        var container = document.querySelector('.toast-container');
        if (!container) {
            container = document.createElement('div');
            container.className = 'toast-container position-fixed top-0 end-0 p-3';
            container.style.zIndex = '1090';
            document.body.appendChild(container);
        }
        var toastEl = document.createElement('div');
        toastEl.className = 'toast align-items-center border-0 ' + (res.err ? 'text-bg-danger' : 'text-bg-success');
        toastEl.setAttribute('role', 'status');
        toastEl.innerHTML = '<div class="d-flex"><div class="toast-body"></div><button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Đóng"></button></div>';
        toastEl.querySelector('.toast-body').textContent = text;
        container.appendChild(toastEl);
        bootstrap.Toast.getOrCreateInstance(toastEl, { delay: 3500 }).show();
        toastEl.addEventListener('hidden.bs.toast', function () { toastEl.remove(); });
    })
    .catch(function () { form.submit(); }); // Fallback nếu lỗi mạng
});
