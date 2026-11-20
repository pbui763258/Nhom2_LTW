using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Repositories
{
    public interface IYeuThichRepository
    {
        HashSet<int> GetIds(int maTK);
        List<DongHo> GetDongHos(int maTK);
        /// <summary>Thêm vào yêu thích nếu chưa có, ngược lại bỏ. Trả về true nếu đang yêu thích sau khi gọi.</summary>
        bool Toggle(int maTK, int maDH);
    }

    public class YeuThichRepository : IYeuThichRepository
    {
        private readonly ChronoDbContext _ctx;
        public YeuThichRepository(ChronoDbContext ctx) => _ctx = ctx;

        public HashSet<int> GetIds(int maTK) =>
            _ctx.YeuThiches.AsNoTracking().Where(y => y.MaTk == maTK).Select(y => y.MaDh).ToHashSet();

        public List<DongHo> GetDongHos(int maTK) =>
            _ctx.DongHos.AsNoTracking()
                .Include(d => d.MaThNavigation).Include(d => d.MaLmNavigation).Include(d => d.DanhGia)
                .Where(d => d.TrangThai == 1 && d.YeuThiches.Any(y => y.MaTk == maTK))
                .ToList();

        public bool Toggle(int maTK, int maDH)
        {
            var y = _ctx.YeuThiches.FirstOrDefault(x => x.MaTk == maTK && x.MaDh == maDH);
            if (y != null) { _ctx.YeuThiches.Remove(y); _ctx.SaveChanges(); return false; }
            if (!_ctx.DongHos.Any(d => d.MaDh == maDH && d.TrangThai == 1)) return false;
            _ctx.YeuThiches.Add(new YeuThich { MaTk = maTK, MaDh = maDH, NgayThem = DateTime.Now });
            _ctx.SaveChanges();
            return true;
        }
    }
}
