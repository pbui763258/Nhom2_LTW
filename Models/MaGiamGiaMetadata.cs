using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Models;

// Model được scaffold từ DB nên không có Data Annotation; khai báo ở đây để có validation phía client (jQuery) lẫn server.
[ModelMetadataType(typeof(MaGiamGiaMeta))]
public partial class MaGiamGium { }

public class MaGiamGiaMeta
{
    [Required(ErrorMessage = "Nhập mã giảm giá."), StringLength(30, ErrorMessage = "Tối đa 30 ký tự.")]
    public string Ma { get; set; } = null!;
    [Range(1, 1_000_000_000, ErrorMessage = "Giá trị phải lớn hơn 0.")]
    public decimal GiaTri { get; set; }
    [Range(0, 1_000_000_000, ErrorMessage = "Không được âm.")]
    public decimal DonToiThieu { get; set; }
    [Range(0, 100000, ErrorMessage = "Số lượt từ 0 đến 100000.")]
    public int SoLuong { get; set; }
}
