using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Repositories;

public interface IYeuThichRepository
{
    HashSet<int> GetIds(int maTK);
    List<int> GetIdsMoiNhat(int maTK);
    /// <summary>Đang thích thì bỏ thích, chưa thích thì thêm. Trả về trạng thái sau khi đổi (true = đang thích).</summary>
    bool Toggle(int maTK, int maDH);
}

public interface IMaGiamGiaRepository
{
    MaGiamGia? GetByMa(string ma);
    List<MaGiamGia> GetAll();
    void Insert(MaGiamGia g);
    void SetTrangThai(int maGG, int trangThai);
}

public class YeuThichRepository : IYeuThichRepository
{
    private readonly ChronoDbContext _ctx;
    public YeuThichRepository(ChronoDbContext ctx) => _ctx = ctx;

    public HashSet<int> GetIds(int maTK) => _ctx.YeuThichs.AsNoTracking().Where(y => y.MaTK == maTK).Select(y => y.MaDH).ToHashSet();

    public List<int> GetIdsMoiNhat(int maTK) =>
        _ctx.YeuThichs.AsNoTracking().Where(y => y.MaTK == maTK).OrderByDescending(y => y.NgayThem).Select(y => y.MaDH).ToList();

    public bool Toggle(int maTK, int maDH)
    {
        var y = _ctx.YeuThichs.FirstOrDefault(x => x.MaTK == maTK && x.MaDH == maDH);
        if (y != null) { _ctx.YeuThichs.Remove(y); _ctx.SaveChanges(); return false; }
        _ctx.YeuThichs.Add(new YeuThich { MaTK = maTK, MaDH = maDH });
        _ctx.SaveChanges();
        return true;
    }
}

public class MaGiamGiaRepository : IMaGiamGiaRepository
{
    private readonly ChronoDbContext _ctx;
    public MaGiamGiaRepository(ChronoDbContext ctx) => _ctx = ctx;

    public MaGiamGia? GetByMa(string ma) => _ctx.MaGiamGias.AsNoTracking().FirstOrDefault(g => g.Ma == ma.Trim());
    public List<MaGiamGia> GetAll() => _ctx.MaGiamGias.AsNoTracking().OrderByDescending(g => g.MaGG).ToList();
    public void Insert(MaGiamGia g) { _ctx.MaGiamGias.Add(g); _ctx.SaveChanges(); }
    public void SetTrangThai(int maGG, int trangThai) =>
        _ctx.MaGiamGias.Where(g => g.MaGG == maGG).ExecuteUpdate(s => s.SetProperty(g => g.TrangThai, trangThai));
}
