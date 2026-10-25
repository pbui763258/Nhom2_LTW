using System.Linq.Expressions;
using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Repositories;

public class DongHoRepository : IDongHoRepository
{
    private readonly ChronoDbContext _ctx;
    public DongHoRepository(ChronoDbContext ctx) => _ctx = ctx;

    // Phép chiếu: entity -> DongHo đủ thông tin hiển thị (tên thương hiệu, loại máy, giá hiện tại, điểm đánh giá).
    // EF dịch thành 1 câu SELECT có JOIN và 2 truy vấn con.
    private static readonly Expression<Func<DongHo, DongHo>> Proj = d => new DongHo
    {
        MaDH = d.MaDH, TenDH = d.TenDH,
        MaTH = d.MaTH, TenTH = d.ThuongHieu.TenTH,
        MaLM = d.MaLM, TenLM = d.LoaiMay.TenLM,
        GiaBan = d.GiaBan, GiaKhuyenMai = d.GiaKhuyenMai, SoLuongTon = d.SoLuongTon, AnhBia = d.AnhBia,
        ChatLieuDay = d.ChatLieuDay, Kinh = d.Kinh, GioiTinh = d.GioiTinh, PhongCach = d.PhongCach, DuongKinh = d.DuongKinh,
        ChongNuoc = d.ChongNuoc, BaoHanh = d.BaoHanh, MoTa = d.MoTa, TrangThai = d.TrangThai, NgayTao = d.NgayTao,
        GiaHienTai = d.GiaKhuyenMai ?? d.GiaBan,
        DiemTB = d.DanhGias.Average(x => (double?)x.SoSao),
        SoDanhGia = d.DanhGias.Count()
    };

    private IQueryable<DongHo> Base(bool onlyActive) =>
        _ctx.DongHos.AsNoTracking().Where(d => !onlyActive || d.TrangThai == 1);

    private static string? Blank(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    public (List<DongHo> Items, int Total) Search(ShopFilter f, bool onlyActive = true)
    {
        var q = Base(onlyActive);

        // Điều kiện nào không có giá trị thì bỏ qua
        var dsMaTH = f.MaTH;
        if (dsMaTH.Count > 0) q = q.Where(d => dsMaTH.Contains(d.MaTH));
        var maLM = f.MaLM;
        if (maLM.HasValue) q = q.Where(d => d.MaLM == maLM.Value);
        var giaTu = f.GiaTu;
        if (giaTu.HasValue) q = q.Where(d => (d.GiaKhuyenMai ?? d.GiaBan) >= giaTu.Value);
        var giaDen = f.GiaDen;
        if (giaDen.HasValue) q = q.Where(d => (d.GiaKhuyenMai ?? d.GiaBan) <= giaDen.Value);
        var chatLieu = Blank(f.ChatLieuDay);
        if (chatLieu != null) q = q.Where(d => d.ChatLieuDay == chatLieu);
        var gioiTinh = Blank(f.GioiTinh);
        if (gioiTinh != null) q = q.Where(d => d.GioiTinh == gioiTinh);
        var phongCach = Blank(f.PhongCach);
        if (phongCach != null) q = q.Where(d => d.PhongCach == phongCach);
        var tuKhoa = Blank(f.TuKhoa);
        if (tuKhoa != null) q = q.Where(d => d.TenDH.Contains(tuKhoa));   // EF tự escape ký tự đặc biệt của LIKE

        var total = q.Count();

        // Chỉ cho phép các kiểu sắp xếp có sẵn
        IQueryable<DongHo> sorted = f.SapXep switch
        {
            "giatang" => q.OrderBy(d => d.GiaKhuyenMai ?? d.GiaBan).ThenByDescending(d => d.MaDH),
            "giagiam" => q.OrderByDescending(d => d.GiaKhuyenMai ?? d.GiaBan).ThenByDescending(d => d.MaDH),
            _ => q.OrderByDescending(d => d.NgayTao).ThenByDescending(d => d.MaDH)
        };
        var size = Math.Clamp(f.SoDong, 1, 500);
        var page = Math.Max(1, f.Trang);
        var items = sorted.Skip((page - 1) * size).Take(size).Select(Proj).ToList();
        return (items, total);
    }

    public List<DongHo> GetKhuyenMai(int top) =>
        Base(true).Where(d => d.GiaKhuyenMai != null)
                  .OrderByDescending(d => d.NgayTao).Take(top).Select(Proj).ToList();

    // Bán chạy = tổng số lượng trong các đơn chưa hủy; chưa có đơn nào thì danh sách rỗng
    public List<DongHo> GetBanChay(int top)
    {
        var xepHang = _ctx.ChiTietDonHangs.AsNoTracking()
            .Where(c => c.DonHang.TrangThai != 3)
            .GroupBy(c => c.MaDH)
            .Select(g => new { MaDH = g.Key, Ban = g.Sum(c => c.SoLuong) })
            .OrderByDescending(x => x.Ban)
            .ToList();
        var ids = xepHang.Select(x => x.MaDH).ToList();
        var dongHos = Base(true).Where(d => ids.Contains(d.MaDH)).Select(Proj).ToList();
        return ids.Select(id => dongHos.FirstOrDefault(d => d.MaDH == id))
                  .OfType<DongHo>().Take(top).ToList();      // giữ thứ tự bán chạy, bỏ mẫu đã ngừng bán
    }

    public List<DongHo> GetByIds(IEnumerable<int> ids)
    {
        var list = ids.ToList();
        var found = Base(true).Where(d => list.Contains(d.MaDH)).Select(Proj).ToList();
        return list.Select(id => found.FirstOrDefault(d => d.MaDH == id)).OfType<DongHo>().ToList();
    }

    public DongHo? GetById(int id, bool onlyActive = false) =>
        Base(onlyActive).Where(d => d.MaDH == id).Select(Proj).FirstOrDefault();

    public List<string> GetHinhAnh(int maDH) =>
        _ctx.HinhAnhs.AsNoTracking().Where(h => h.MaDH == maDH).OrderBy(h => h.ThuTu).Select(h => h.DuongDan).ToList();

    public List<string> GetChatLieuDay() =>
        _ctx.DongHos.AsNoTracking().Where(d => d.ChatLieuDay != null && d.TrangThai == 1)
            .Select(d => d.ChatLieuDay!).Distinct().OrderBy(x => x).ToList();

    public void Insert(DongHo d)
    {
        _ctx.DongHos.Add(d);      // NgayTao để trống -> SQL Server tự điền GETDATE()
        _ctx.SaveChanges();
    }

    public void Update(DongHo d)
    {
        var e = _ctx.DongHos.Find(d.MaDH);
        if (e == null) return;
        e.TenDH = d.TenDH; e.MaTH = d.MaTH; e.MaLM = d.MaLM;
        e.GiaBan = d.GiaBan; e.GiaKhuyenMai = d.GiaKhuyenMai; e.SoLuongTon = d.SoLuongTon;
        e.AnhBia = d.AnhBia; e.ChatLieuDay = d.ChatLieuDay; e.Kinh = d.Kinh; e.GioiTinh = d.GioiTinh; e.PhongCach = d.PhongCach;
        e.DuongKinh = d.DuongKinh; e.ChongNuoc = d.ChongNuoc; e.BaoHanh = d.BaoHanh;
        e.MoTa = d.MoTa; e.TrangThai = d.TrangThai;
        _ctx.SaveChanges();       // chỉ UPDATE những cột thật sự đổi; không đụng NgayTao
    }

    // Xóa mềm: ngừng bán / bán lại
    public void SetTrangThai(int maDH, int trangThai) =>
        _ctx.DongHos.Where(d => d.MaDH == maDH).ExecuteUpdate(s => s.SetProperty(d => d.TrangThai, trangThai));

    // Xóa cứng chỉ khi chưa từng nằm trong đơn nào (tránh lỗi khóa ngoại và mất lịch sử đơn)
    public bool DeleteIfNeverSold(int maDH)
    {
        if (_ctx.ChiTietDonHangs.Any(c => c.MaDH == maDH)) return false;
        return _ctx.DongHos.Where(d => d.MaDH == maDH).ExecuteDelete() > 0;
    }
}
