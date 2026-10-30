document.addEventListener("DOMContentLoaded", function () {
    const S = window.CHRONO_STATS;
    if (!S || typeof Chart === 'undefined') return;

    // Quét dọn bộ nhớ: Hủy các biểu đồ cũ nếu bạn dùng Hot Reload để chống lỗi đè Canvas
    for (let id in Chart.instances) {
        Chart.instances[id].destroy();
    }

    const C = { forest: '#0F3D3A', teal: '#2F7F78', brass: '#B8893B', sand: '#E3C98A', red: '#C8433F', amber: '#E0A93B', grey: '#9AA7A4', grid: '#E6ECEA', text: '#546664' };
    const reduce = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    Chart.defaults.font.family = "'Be Vietnam Pro', system-ui, sans-serif";
    Chart.defaults.font.size = 12;
    Chart.defaults.color = C.text;
    // Animation bật mặc định cho toàn cục
    Chart.defaults.animation = reduce ? false : { duration: 700, easing: 'easeOutQuart' };
    Chart.defaults.plugins.legend.labels.usePointStyle = true;
    Chart.defaults.plugins.legend.labels.boxWidth = 8;
    Chart.defaults.plugins.tooltip.backgroundColor = '#11201F';
    Chart.defaults.plugins.tooltip.padding = 10;
    Chart.defaults.plugins.tooltip.cornerRadius = 8;
    Chart.defaults.plugins.tooltip.boxPadding = 4;

    const nf = new Intl.NumberFormat('vi-VN');
    const money = v => nf.format(v) + '₫';
    const compact = v => {
        const f = (x, d) => (+x.toFixed(d)).toString().replace('.', ',');
        if (v >= 1e9) return f(v / 1e9, 1) + ' tỷ';
        if (v >= 1e6) return f(v / 1e6, 1) + ' tr';
        if (v >= 1e3) return f(v / 1e3, 0) + 'k';
        return v;
    };
    const cut = (s, n) => (s.length > n ? s.slice(0, n - 1) + '…' : s);
    const el = id => document.getElementById(id);
    
    // Hàm sinh Gradient (thủ phạm khiến animation bị crash nếu không tắt animation)
    const gradient = (from, to) => ctx => {
        const { chart } = ctx, a = chart.chartArea;
        if (!a) return from; 
        const g = chart.ctx.createLinearGradient(0, a.top, 0, a.bottom);
        g.addColorStop(0, from); g.addColorStop(1, to);
        return g;
    };

    const drawChart = (id, config) => {
        const canvas = el(id);
        if (!canvas) return;
        new Chart(canvas, config);
    };

    // 1) Doanh thu (cột) + số đơn (đường, trục phải)
    drawChart('chartDoanhThu', {
        data: {
            labels: S.thang.labels,
            datasets: [
                { type: 'bar', label: 'Doanh thu', data: S.thang.doanhThu, yAxisID: 'y', order: 2,
                  backgroundColor: gradient(C.teal, C.forest), borderRadius: 8, borderSkipped: false, maxBarThickness: 56 },
                { type: 'line', label: 'Số đơn', data: S.thang.soDon, yAxisID: 'y1', order: 1,
                  borderColor: C.brass, backgroundColor: C.brass, borderWidth: 3, tension: .35,
                  pointRadius: 5, pointHoverRadius: 7, pointBorderColor: '#fff', pointBorderWidth: 2 }
            ]
        },
        options: {
            // FIX: BẮT BUỘC TẮT ANIMATION Ở ĐÂY ĐỂ CHỐNG CRASH KHI VẼ GRADIENT
            animation: false, 
            
            responsive: true, maintainAspectRatio: false, interaction: { mode: 'index', intersect: false },
            scales: {
                x: { grid: { display: false } },
                y: { beginAtZero: true, grid: { color: C.grid }, border: { display: false }, ticks: { callback: compact } },
                y1: { position: 'right', beginAtZero: true, grid: { display: false }, border: { display: false },
                      ticks: { precision: 0 }, suggestedMax: Math.max(4, ...S.thang.soDon, 0) + 1 }
            },
            plugins: {
                legend: { position: 'bottom' },
                tooltip: { callbacks: { label: c => c.dataset.yAxisID === 'y' ? ' Doanh thu: ' + money(c.parsed.y) : ' Số đơn: ' + c.parsed.y } }
            }
        }
    });

    // 2) Trạng thái đơn hàng (doughnut, tổng ở giữa)
    const stColor = { 'Chờ xử lý': C.amber, 'Đang giao': C.teal, 'Đã giao': C.forest, 'Đã hủy': C.red, 'Khác': C.grey };
    const centerText = {
        id: 'centerText',
        afterDraw(chart) {
            const { ctx, chartArea: a } = chart;
            if (!a) return; // Chặn crash JS khi Canvas chưa có kích thước
            const total = chart.data.datasets[0].data.reduce((x, y) => x + y, 0);
            const cx = (a.left + a.right) / 2, cy = (a.top + a.bottom) / 2;
            ctx.save(); ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
            ctx.fillStyle = C.forest; ctx.font = "700 28px 'Josefin Sans', sans-serif"; ctx.fillText(nf.format(total), cx, cy - 8);
            ctx.fillStyle = C.text; ctx.font = "12px 'Be Vietnam Pro', sans-serif"; ctx.fillText('đơn hàng', cx, cy + 14);
            ctx.restore();
        }
    };
    
    drawChart('chartTrangThai', {
        type: 'doughnut',
        data: { labels: S.trangThai.labels, datasets: [{ data: S.trangThai.values, backgroundColor: S.trangThai.labels.map(l => stColor[l] || C.grey), borderColor: '#fff', borderWidth: 3, hoverOffset: 6 }] },
        options: {
            responsive: true, maintainAspectRatio: false, cutout: '68%',
            plugins: {
                legend: { position: 'bottom' },
                tooltip: { callbacks: { label: c => {
                    const t = c.dataset.data.reduce((x, y) => x + y, 0);
                    return ` ${c.label}: ${c.parsed} đơn (${(c.parsed * 100 / t).toFixed(1).replace('.', ',')}%)`;
                } } }
            }
        },
        plugins: [centerText]
    });

    // 3) Top bán chạy (cột ngang)
    drawChart('chartBanChay', {
        type: 'bar',
        data: { labels: S.banChay.labels, datasets: [{ label: 'Đã bán', data: S.banChay.values, backgroundColor: C.brass, hoverBackgroundColor: '#8F6A2B', borderRadius: 8, borderSkipped: false, maxBarThickness: 28 }] },
        options: {
            indexAxis: 'y', responsive: true, maintainAspectRatio: false,
            scales: {
                x: { beginAtZero: true, grid: { color: C.grid }, border: { display: false }, ticks: { precision: 0 } },
                y: { grid: { display: false }, ticks: { callback(v) { return cut(this.getLabelForValue(v), 28); } } }
            },
            plugins: { legend: { display: false }, tooltip: { callbacks: { label: c => ' Đã bán: ' + c.parsed.x + ' chiếc' } } }
        }
    });

    // 4) Đã bán vs tồn kho theo thương hiệu (cột nhóm)
    drawChart('chartThuongHieu', {
        type: 'bar',
        data: {
            labels: S.thuongHieu.labels,
            datasets: [
                { label: 'Đã bán', data: S.thuongHieu.daBan, backgroundColor: C.brass, borderRadius: 6, borderSkipped: false, maxBarThickness: 26 },
                { label: 'Tồn kho', data: S.thuongHieu.ton, backgroundColor: C.forest, borderRadius: 6, borderSkipped: false, maxBarThickness: 26 }
            ]
        },
        options: {
            responsive: true, maintainAspectRatio: false, interaction: { mode: 'index', intersect: false },
            scales: {
                x: { grid: { display: false }, ticks: { callback(v) { return cut(this.getLabelForValue(v), 12); } } },
                y: { beginAtZero: true, grid: { color: C.grid }, border: { display: false }, ticks: { precision: 0 } }
            },
            plugins: { legend: { position: 'bottom' } }
        }
    });
});