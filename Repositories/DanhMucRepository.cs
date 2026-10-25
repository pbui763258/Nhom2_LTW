using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Repositories;

// Thương hiệu và Loại máy là 2 entity riêng; lớp DanhMuc chỉ là dữ liệu chung cho form/giao diện quản trị.
public class DanhMucRepository : IDanhMucRepository
{
    private readonly ChronoDbContext _ctx;
    public DanhMucRepository(ChronoDbContext ctx) => _ctx = ctx;

    private static bool LaLoaiMay(string loai) => loai == "loaimay";

    public List<DanhMuc> GetAll(string loai, bool onlyActive = false) => LaLoaiMay(loai)
        ? _ctx.LoaiMays.AsNoTracking().Where(x => !onlyActive || x.TrangThai == 1).OrderBy(x => x.TenLM)
              .Select(x => new DanhMuc { Ma = x.MaLM, Ten = x.TenLM, MoTa = x.MoTa, TrangThai = x.TrangThai }).ToList()
        : _ctx.ThuongHieus.AsNoTracking().Where(x => !onlyActive || x.TrangThai == 1).OrderBy(x => x.TenTH)
              .Select(x => new DanhMuc { Ma = x.MaTH, Ten = x.TenTH, MoTa = x.MoTa, TrangThai = x.TrangThai }).ToList();

    public DanhMuc? GetById(string loai, int id) => LaLoaiMay(loai)
        ? _ctx.LoaiMays.AsNoTracking().Where(x => x.MaLM == id)
              .Select(x => new DanhMuc { Ma = x.MaLM, Ten = x.TenLM, MoTa = x.MoTa, TrangThai = x.TrangThai }).FirstOrDefault()
        : _ctx.ThuongHieus.AsNoTracking().Where(x => x.MaTH == id)
              .Select(x => new DanhMuc { Ma = x.MaTH, Ten = x.TenTH, MoTa = x.MoTa, TrangThai = x.TrangThai }).FirstOrDefault();

    public void Insert(string loai, DanhMuc m)
    {
        if (LaLoaiMay(loai)) _ctx.LoaiMays.Add(new LoaiMay { TenLM = m.Ten, MoTa = m.MoTa, TrangThai = m.TrangThai });
        else _ctx.ThuongHieus.Add(new ThuongHieu { TenTH = m.Ten, MoTa = m.MoTa, TrangThai = m.TrangThai });
        _ctx.SaveChanges();
    }

    public void Update(string loai, DanhMuc m)
    {
        if (LaLoaiMay(loai))
        {
            var e = _ctx.LoaiMays.Find(m.Ma);
            if (e == null) return;
            e.TenLM = m.Ten; e.MoTa = m.MoTa; e.TrangThai = m.TrangThai;
        }
        else
        {
            var e = _ctx.ThuongHieus.Find(m.Ma);
            if (e == null) return;
            e.TenTH = m.Ten; e.MoTa = m.MoTa; e.TrangThai = m.TrangThai;
        }
        _ctx.SaveChanges();
    }

    public void SetTrangThai(string loai, int id, int trangThai)
    {
        if (LaLoaiMay(loai)) _ctx.LoaiMays.Where(x => x.MaLM == id).ExecuteUpdate(s => s.SetProperty(x => x.TrangThai, trangThai));
        else _ctx.ThuongHieus.Where(x => x.MaTH == id).ExecuteUpdate(s => s.SetProperty(x => x.TrangThai, trangThai));
    }
}
