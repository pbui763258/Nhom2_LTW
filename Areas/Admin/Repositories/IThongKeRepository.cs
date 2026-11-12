using ChronoWatch.ViewModels;
namespace ChronoWatch.Repositories
{
    public interface IThongKeRepository
    {
       Task<ThongKeViewModel> GetThongKeAsync();
    }
}