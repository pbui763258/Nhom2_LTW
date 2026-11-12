namespace ChronoWatch.ViewModels
   {
       public class ThongKeItem
       {
           public string Nhan { get; set; } = "";
           public decimal GiaTri { get; set; }
       }

       public class ThongKeThang
       {
           public int Nam { get; set; }
           public int Thang { get; set; }
           public decimal DoanhThu { get; set; }
           public int SoDon { get; set; }
           public string Nhan => $"{Thang:00}/{Nam}";
       }

       public class ThuongHieuStat
       {
           public string Ten { get; set; } = "";
           public int DaBan { get; set; }
           public int Ton { get; set; }
       }

       public class ThongKeViewModel
       {
           public decimal TongDoanhThu { get; set; }
           public int TongDon { get; set; }
           public int DonChoXuLy { get; set; }
           public int SoKhachHang { get; set; }
           public int SoDongHoDangBan { get; set; }
           public List<ThongKeItem> BanChay { get; set; } = new();
           public List<ThongKeThang> DoanhThuThang { get; set; } = new();
           public List<ThongKeItem> TrangThaiDon { get; set; } = new();
           public List<ThuongHieuStat> TheoThuongHieu { get; set; } = new();
           public List<ThongKeItem> SapHet { get; set; } = new();
       }
   }