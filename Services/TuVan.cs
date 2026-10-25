using ChronoWatch.Models;
namespace ChronoWatch.Services;

public static class TuVan
{
    // Điểm cho từng tiêu chí khách đã chọn. Ngân sách và giới tính là điều kiện bắt buộc (không có điểm).
    private const int DiemPhongCach = 40, DiemLoaiMay = 25, DiemDay = 20, DiemThuongHieu = 25;

    /// <summary>Lọc theo ngân sách/giới tính/còn hàng rồi chấm điểm các tiêu chí còn lại, điểm cao xếp trước, bằng điểm thì giá thấp trước.</summary>
    public static List<GoiY> Xep(IEnumerable<DongHo> ds, TuVanForm f, int top = 6)
    {
        var (tu, den) = f.Khoang();
        var toiDa = (f.PhongCach != null ? DiemPhongCach : 0) + (f.MaLM != null ? DiemLoaiMay : 0)
                  + (f.ChatLieuDay != null ? DiemDay : 0) + (f.MaTH != null ? DiemThuongHieu : 0);
        var kq = new List<GoiY>();
        foreach (var d in ds)
        {
            if (d.TrangThai != 1 || d.SoLuongTon <= 0) continue;
            if (tu.HasValue && d.GiaHienTai < tu) continue;
            if (den.HasValue && d.GiaHienTai > den) continue;
            if (f.GioiTinh != null && d.GioiTinh != f.GioiTinh && d.GioiTinh != "Unisex") continue;

            var diem = 0; var ly = new List<string>();
            if (f.PhongCach != null && d.PhongCach == f.PhongCach) { diem += DiemPhongCach; ly.Add($"Phong cách {d.PhongCach}"); }
            if (f.MaLM != null && d.MaLM == f.MaLM) { diem += DiemLoaiMay; ly.Add($"Máy {d.TenLM}"); }
            if (f.ChatLieuDay != null && d.ChatLieuDay == f.ChatLieuDay) { diem += DiemDay; ly.Add(d.ChatLieuDay); }
            if (f.MaTH != null && d.MaTH == f.MaTH) { diem += DiemThuongHieu; ly.Add($"Hãng {d.TenTH}"); }
            if (d.GiaKhuyenMai.HasValue) { diem += 5; ly.Add($"Đang giảm {d.PhanTramGiam}%"); }
            if (d.SoDanhGia > 0 && d.DiemTB >= 4) { diem += 10; ly.Add($"Khách đánh giá {d.DiemTB:0.0}★"); }
            kq.Add(new GoiY(d, diem, toiDa == 0 ? 0 : Math.Min(100, diem * 100 / toiDa), ly));
        }
        return kq.OrderByDescending(x => x.Diem).ThenBy(x => x.D.GiaHienTai).Take(top).ToList();
    }
}
