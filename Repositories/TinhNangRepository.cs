using ChronoWatch.Data;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Repositories
{
    public interface IYeuThichRepository
    {
        HashSet<int> GetIds(int maTK);
    }

    public class YeuThichRepository : IYeuThichRepository
    {
        private readonly ChronoDbContext _ctx;
        public YeuThichRepository(ChronoDbContext ctx) => _ctx = ctx;

        public HashSet<int> GetIds(int maTK) => 
            _ctx.YeuThiches.AsNoTracking().Where(y => y.MaTk == maTK).Select(y => y.MaDh).ToHashSet();
    }
}