using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.Services;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Repositories;

public interface IDonHangRepository
{
    /// <summary>Tạo đơn + trừ kho + dùng mã giảm giá trong 1 transaction. Loi != null thì không có gì được lưu.</summary>
    (int MaDon, string? Loi) Create(int maTK, string ten, string sdt, string diaChi, string? ghiChu, string phuongThuc, string? maGiam, Dictionary<int, int> gio);
    List<DonHang> GetAll(int? trangThai);
    List<DonHang> GetByTaiKhoan(int maTK);
    DonHang? GetById(int maDon);      // kèm lịch sử trạng thái
    DonHang? GanNhat(int maTK);       // đơn mới nhất của khách (chỉ tên, SĐT, địa chỉ) để điền sẵn form thanh toán
    /// <summary>Chỉ cho: 0→1, 1→2, 0/1→3 (hủy thì cộng lại kho và lượt mã giảm giá). false nếu không hợp lệ.</summary>
    bool DoiTrangThai(int maDon, int moi);
}

public interface IDanhGiaRepository
{
    List<DanhGiaItem> GetByDongHo(int maDH);
    void Save(int maDH, int maTK, int soSao, string? noiDung);
}

public class DonHangRepository : IDonHangRepository
{
    private readonly ChronoDbContext _ctx;
    public DonHangRepository(ChronoDbContext ctx) => _ctx = ctx;

    public (int MaDon, string? Loi) Create(int maTK, string ten, string sdt, string diaChi, string? ghiChu, string phuongThuc, string? maGiam, Dictionary<int, int> gio)
    {
        using var tx = _ctx.Database.BeginTransaction();   // không Commit thì tự Rollback khi thoát
        var gia = new Dictionary<int, decimal>();
        foreach (var (id, sl) in gio)
        {
            // Trừ kho chỉ khi còn đủ hàng (1 câu UPDATE có điều kiện nên 2 người mua cùng lúc không làm tồn kho âm)
            var n = _ctx.DongHos.Where(d => d.MaDH == id && d.TrangThai == 1 && d.SoLuongTon >= sl)
                        .ExecuteUpdate(s => s.SetProperty(d => d.SoLuongTon, d => d.SoLuongTon - sl));
            if (n == 0) return (0, "Có sản phẩm đã hết hàng hoặc không đủ số lượng. Vui lòng kiểm tra lại giỏ hàng.");
            gia[id] = _ctx.DongHos.AsNoTracking().Where(d => d.MaDH == id).Select(d => d.GiaKhuyenMai ?? d.GiaBan).First();
        }
        var tamTinh = gio.Sum(kv => gia[kv.Key] * kv.Value);   // giá luôn lấy từ DB, không tin dữ liệu từ trình duyệt

        decimal giam = 0;
        string? maDung = null;
        if (!string.IsNullOrWhiteSpace(maGiam))
        {
            var g = _ctx.MaGiamGias.AsNoTracking().FirstOrDefault(x => x.Ma == maGiam.Trim());
            var (tien, loi) = GiamGia.Tinh(g, tamTinh, DateTime.Now);
            if (loi != null) return (0, loi);
            var maGG = g!.MaGG;
            // Trừ 1 lượt chỉ khi còn lượt (tránh 2 người dùng nốt lượt cuối cùng lúc)
            var n = _ctx.MaGiamGias.Where(x => x.MaGG == maGG && x.SoLuong > 0)
                        .ExecuteUpdate(s => s.SetProperty(x => x.SoLuong, x => x.SoLuong - 1));
            if (n == 0) return (0, "Mã giảm giá đã hết lượt dùng.");
            giam = tien; maDung = g.Ma;
        }

        var don = new DonHang
        {
            NgayDat = DateTime.Now, TrangThai = 0, MaTK = maTK,
            HoTenNhan = ten, SoDienThoai = sdt, DiaChi = diaChi, GhiChu = ghiChu, PhuongThucTT = phuongThuc,
            MaGiamGia = maDung, TienGiam = maDung == null ? null : giam,
            TongTien = tamTinh - giam,
            ChiTiets = gio.Select(kv => new ChiTietDonHang { MaDH = kv.Key, SoLuong = kv.Value, DonGia = gia[kv.Key] }).ToList()
        };
        _ctx.DonHangs.Add(don);          // EF thêm cả đơn lẫn các dòng chi tiết, tự điền MaDon
        _ctx.SaveChanges();
        _ctx.LichSuDons.Add(new LichSuDon { MaDon = don.MaDon, TrangThai = 0, ThoiGian = DateTime.Now });
        _ctx.SaveChanges();
        tx.Commit();
        return (don.MaDon, null);
    }

    public bool DoiTrangThai(int maDon, int moi)
    {
        using var tx = _ctx.Database.BeginTransaction();
        var cu = _ctx.DonHangs.AsNoTracking().Where(o => o.MaDon == maDon)
                     .Select(o => new { o.TrangThai, o.MaGiamGia }).FirstOrDefault();
        if (cu == null) return false;
        var tt = cu.TrangThai;
        if (!((tt == 0 && moi is 1 or 3) || (tt == 1 && moi is 2 or 3))) return false;

        // Điều kiện TrangThai == tt để nếu ai đó vừa đổi đơn này thì không ghi đè
        var n = _ctx.DonHangs.Where(o => o.MaDon == maDon && o.TrangThai == tt)
                             .ExecuteUpdate(s => s.SetProperty(o => o.TrangThai, moi));
        if (n == 0) return false;
        _ctx.LichSuDons.Add(new LichSuDon { MaDon = maDon, TrangThai = moi, ThoiGian = DateTime.Now });
        _ctx.SaveChanges();

        if (moi == 3)   // hủy đơn -> trả hàng về kho và trả lại 1 lượt mã giảm giá
        {
            var items = _ctx.ChiTietDonHangs.AsNoTracking().Where(c => c.MaDon == maDon)
                            .Select(c => new { c.MaDH, c.SoLuong }).ToList();
            foreach (var i in items)
                _ctx.DongHos.Where(d => d.MaDH == i.MaDH)
                            .ExecuteUpdate(s => s.SetProperty(d => d.SoLuongTon, d => d.SoLuongTon + i.SoLuong));
            if (cu.MaGiamGia != null)
                _ctx.MaGiamGias.Where(g => g.Ma == cu.MaGiamGia)
                               .ExecuteUpdate(s => s.SetProperty(g => g.SoLuong, g => g.SoLuong + 1));
        }
        tx.Commit();
        return true;
    }

    // Đọc đơn kèm các dòng chi tiết (tên + ảnh đồng hồ) để hiển thị
    private List<DonHang> Load(IQueryable<DonHang> q)
    {
        var list = q.AsNoTracking().OrderByDescending(o => o.NgayDat).ThenByDescending(o => o.MaDon).Take(100).ToList();
        if (list.Count == 0) return list;

        var ids = list.Select(o => o.MaDon).ToList();
        var items = _ctx.ChiTietDonHangs.AsNoTracking().Where(c => ids.Contains(c.MaDon))
            .Select(c => new { c.MaDon, c.MaDH, c.DongHo.TenDH, c.DongHo.AnhBia, c.SoLuong, c.DonGia }).ToList();
        foreach (var d in list)
            d.Items = items.Where(x => x.MaDon == d.MaDon)
                           .Select(x => new DonHangItem { MaDH = x.MaDH, TenDH = x.TenDH, AnhBia = x.AnhBia, SoLuong = x.SoLuong, DonGia = x.DonGia })
                           .ToList();
        return list;
    }

    public List<DonHang> GetAll(int? trangThai) => Load(_ctx.DonHangs.Where(o => trangThai == null || o.TrangThai == trangThai));
    public List<DonHang> GetByTaiKhoan(int maTK) => Load(_ctx.DonHangs.Where(o => o.MaTK == maTK));

    public DonHang? GetById(int maDon)
    {
        var d = Load(_ctx.DonHangs.Where(o => o.MaDon == maDon)).FirstOrDefault();
        if (d != null) d.LichSu = _ctx.LichSuDons.AsNoTracking().Where(l => l.MaDon == maDon).OrderBy(l => l.ThoiGian).ThenBy(l => l.MaLS).ToList();
        return d;
    }

    public DonHang? GanNhat(int maTK) =>
        _ctx.DonHangs.AsNoTracking().Where(o => o.MaTK == maTK && o.DiaChi != null)
            .OrderByDescending(o => o.NgayDat)
            .Select(o => new DonHang { HoTenNhan = o.HoTenNhan, SoDienThoai = o.SoDienThoai, DiaChi = o.DiaChi })
            .FirstOrDefault();
}

public class DanhGiaRepository : IDanhGiaRepository
{
    private readonly ChronoDbContext _ctx;
    public DanhGiaRepository(ChronoDbContext ctx) => _ctx = ctx;

    public List<DanhGiaItem> GetByDongHo(int maDH) =>
        _ctx.DanhGias.AsNoTracking().Where(g => g.MaDH == maDH).OrderByDescending(g => g.NgayTao)
            .Select(g => new { g.TaiKhoan.HoTen, g.SoSao, g.NoiDung, g.NgayTao }).ToList()
            .Select(g => new DanhGiaItem(g.HoTen, g.SoSao, g.NoiDung, g.NgayTao)).ToList();

    // Đánh giá lại thì ghi đè đánh giá cũ
    public void Save(int maDH, int maTK, int soSao, string? noiDung)
    {
        var g = _ctx.DanhGias.FirstOrDefault(x => x.MaDH == maDH && x.MaTK == maTK);
        if (g == null) _ctx.DanhGias.Add(new DanhGia { MaDH = maDH, MaTK = maTK, SoSao = soSao, NoiDung = noiDung });
        else { g.SoSao = soSao; g.NoiDung = noiDung; g.NgayTao = DateTime.Now; }
        _ctx.SaveChanges();
    }
}
