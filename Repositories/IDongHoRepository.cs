using ChronoWatch.Models;
namespace ChronoWatch.Repositories;

public interface IDongHoRepository
{
    (List<DongHo> Items, int Total) Search(ShopFilter f, bool onlyActive = true);
    List<DongHo> GetKhuyenMai(int top);
    List<DongHo> GetBanChay(int top);
    List<DongHo> GetByIds(IEnumerable<int> ids);   // đúng thứ tự ids, bỏ mẫu đã ngừng bán
    DongHo? GetById(int id, bool onlyActive = false);
    List<string> GetHinhAnh(int maDH);
    List<string> GetChatLieuDay();
    void Insert(DongHo d);
    void Update(DongHo d);
    void SetTrangThai(int maDH, int trangThai);
    bool DeleteIfNeverSold(int maDH);
}

public interface IDanhMucRepository
{
    // loai: "thuonghieu" hoặc "loaimay"
    List<DanhMuc> GetAll(string loai, bool onlyActive = false);
    DanhMuc? GetById(string loai, int id);
    void Insert(string loai, DanhMuc m);
    void Update(string loai, DanhMuc m);
    void SetTrangThai(string loai, int id, int trangThai);
}

public interface IThongKeRepository
{
    ThongKeViewModel Get();
}
