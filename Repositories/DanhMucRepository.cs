using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Repositories;

public interface IDanhMucRepository
{
    List<DanhMuc> GetAll(string loai);
    DanhMuc? GetById(string loai, int id);
    void Insert(string loai, DanhMuc m);
    void Update(string loai, DanhMuc m);
    void SetTrangThai(string loai, int id, int trangThai);
    /// <summary>Xóa hẳn. Trả về lý do không xóa được, null nếu thành công.</summary>
    string? Xoa(string loai, int id);
}

// Thương hiệu, Loại máy, Loại khách hàng là 3 entity riêng; lớp DanhMuc chỉ là dữ liệu chung cho form/giao diện quản trị.
// loai: "thuonghieu" | "loaimay" | "loaikh"
public class DanhMucRepository : IDanhMucRepository
{
    private readonly ChronoDbContext _ctx;
    public DanhMucRepository(ChronoDbContext ctx) => _ctx = ctx;

    public List<DanhMuc> GetAll(string loai) => loai switch
    {
        "loaimay" => _ctx.LoaiMays.AsNoTracking().OrderBy(x => x.TenLm)
            .Select(x => new DanhMuc { Ma = x.MaLm, Ten = x.TenLm, MoTa = x.MoTa, TrangThai = x.TrangThai }).ToList(),
        "loaikh" => _ctx.LoaiKhachHangs.AsNoTracking().OrderBy(x => x.MaLoaiKh)
            .Select(x => new DanhMuc { Ma = x.MaLoaiKh, Ten = x.TenLoai, MoTa = x.MoTa, TrangThai = x.TrangThai }).ToList(),
        _ => _ctx.ThuongHieus.AsNoTracking().OrderBy(x => x.TenTh)
            .Select(x => new DanhMuc { Ma = x.MaTh, Ten = x.TenTh, MoTa = x.MoTa, TrangThai = x.TrangThai }).ToList()
    };

    public DanhMuc? GetById(string loai, int id) => loai switch
    {
        "loaimay" => _ctx.LoaiMays.AsNoTracking().Where(x => x.MaLm == id)
            .Select(x => new DanhMuc { Ma = x.MaLm, Ten = x.TenLm, MoTa = x.MoTa, TrangThai = x.TrangThai }).FirstOrDefault(),
        "loaikh" => _ctx.LoaiKhachHangs.AsNoTracking().Where(x => x.MaLoaiKh == id)
            .Select(x => new DanhMuc { Ma = x.MaLoaiKh, Ten = x.TenLoai, MoTa = x.MoTa, TrangThai = x.TrangThai }).FirstOrDefault(),
        _ => _ctx.ThuongHieus.AsNoTracking().Where(x => x.MaTh == id)
            .Select(x => new DanhMuc { Ma = x.MaTh, Ten = x.TenTh, MoTa = x.MoTa, TrangThai = x.TrangThai }).FirstOrDefault()
    };

    public void Insert(string loai, DanhMuc m)
    {
        if (loai == "loaimay") _ctx.LoaiMays.Add(new LoaiMay { TenLm = m.Ten, MoTa = m.MoTa, TrangThai = m.TrangThai });
        else if (loai == "loaikh") _ctx.LoaiKhachHangs.Add(new LoaiKhachHang { TenLoai = m.Ten, MoTa = m.MoTa, TrangThai = m.TrangThai });
        else _ctx.ThuongHieus.Add(new ThuongHieu { TenTh = m.Ten, MoTa = m.MoTa, TrangThai = m.TrangThai });
        _ctx.SaveChanges();
    }

    public void Update(string loai, DanhMuc m)
    {
        if (loai == "loaimay")
        {
            var e = _ctx.LoaiMays.Find(m.Ma);
            if (e == null) return;
            e.TenLm = m.Ten; e.MoTa = m.MoTa; e.TrangThai = m.TrangThai;
        }
        else if (loai == "loaikh")
        {
            var e = _ctx.LoaiKhachHangs.Find(m.Ma);
            if (e == null) return;
            e.TenLoai = m.Ten; e.MoTa = m.MoTa; e.TrangThai = m.TrangThai;
        }
        else
        {
            var e = _ctx.ThuongHieus.Find(m.Ma);
            if (e == null) return;
            e.TenTh = m.Ten; e.MoTa = m.MoTa; e.TrangThai = m.TrangThai;
        }
        _ctx.SaveChanges();
    }

    public void SetTrangThai(string loai, int id, int trangThai)
    {
        if (loai == "loaimay") _ctx.LoaiMays.Where(x => x.MaLm == id).ExecuteUpdate(s => s.SetProperty(x => x.TrangThai, trangThai));
        else if (loai == "loaikh") _ctx.LoaiKhachHangs.Where(x => x.MaLoaiKh == id).ExecuteUpdate(s => s.SetProperty(x => x.TrangThai, trangThai));
        else _ctx.ThuongHieus.Where(x => x.MaTh == id).ExecuteUpdate(s => s.SetProperty(x => x.TrangThai, trangThai));
    }

    // Chỉ xóa được khi không còn đồng hồ / khách hàng nào thuộc mục này
    public string? Xoa(string loai, int id)
    {
        if (loai == "loaikh")
        {
            var ten = _ctx.LoaiKhachHangs.Where(x => x.MaLoaiKh == id).Select(x => x.TenLoai).FirstOrDefault();
            if (ten == LoaiKhachHang.MacDinh) return $"Không xóa được loại mặc định “{LoaiKhachHang.MacDinh}”.";
            var soKhach = _ctx.PhanLoaiKhachHangs.Count(p => p.MaLoaiKh == id);
            if (soKhach > 0) return $"Không thể xóa vì đang có {soKhach} khách hàng thuộc loại này. Hãy chuyển họ sang loại khác, hoặc chọn Ẩn.";
            return _ctx.LoaiKhachHangs.Where(x => x.MaLoaiKh == id).ExecuteDelete() > 0 ? null : "Không tìm thấy mục cần xóa.";
        }
        var dem = loai == "loaimay" ? _ctx.DongHos.Count(d => d.MaLm == id) : _ctx.DongHos.Count(d => d.MaTh == id);
        if (dem > 0) return $"Không thể xóa vì đang có {dem} đồng hồ thuộc mục này. Hãy chuyển các đồng hồ sang mục khác, hoặc chọn Ẩn.";
        var n = loai == "loaimay" ? _ctx.LoaiMays.Where(x => x.MaLm == id).ExecuteDelete() : _ctx.ThuongHieus.Where(x => x.MaTh == id).ExecuteDelete();
        return n > 0 ? null : "Không tìm thấy mục cần xóa.";
    }
}
