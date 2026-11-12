// Ảnh sản phẩm không tồn tại -> thay bằng hình đồng hồ mặc định
(function () {
    var svg = '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 120 120"><rect width="120" height="120" fill="#E3E9E7"/>' +
        '<rect x="47" y="8" width="26" height="30" rx="6" fill="#9FB0AC"/><rect x="47" y="82" width="26" height="30" rx="6" fill="#9FB0AC"/>' +
        '<circle cx="60" cy="60" r="34" fill="#B8893B"/><circle cx="60" cy="60" r="29" fill="#F7F8F5"/>' +
        '<line x1="60" y1="60" x2="60" y2="40" stroke="#0F3D3A" stroke-width="3" stroke-linecap="round"/>' +
        '<line x1="60" y1="60" x2="74" y2="60" stroke="#0F3D3A" stroke-width="2" stroke-linecap="round"/>' +
        '<circle cx="60" cy="60" r="2.5" fill="#0F3D3A"/></svg>';
    var uri = 'data:image/svg+xml;utf8,' + encodeURIComponent(svg);
    document.addEventListener('error', function (e) {
        var el = e.target;
        if (el && el.tagName === 'IMG' && el.dataset.fbText) {      // logo thương hiệu thiếu -> hiện tên
            var t = document.createElement('span');
            t.className = 'fw-bold font-display text-uppercase';
            t.textContent = el.dataset.fbText;
            el.replaceWith(t);
            return;
        }
        if (el && el.tagName === 'IMG' && !el.dataset.fb) {
            el.dataset.fb = '1';
            el.classList.remove('object-fit-cover');
            el.classList.add('object-fit-contain', 'p-2');   // hình mặc định co vừa khung thay vì cắt
            el.src = uri;
        }
    }, true);
})();
