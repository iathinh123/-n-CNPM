using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using QLKS.Models;
namespace QLKS.Models
{
    public class BookingPhongs2
    {
        public string MaPhong { get; set; }
        public string TenPhong { get; set; }

        public DateTime? NgayNhan { get; set; }
        public DateTime? NgayTra { get; set; }
        public int SoDem { get; set; }
        public decimal TongTien { get; set; }
        public decimal DatCoc { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Gmail { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string SDT { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số CCCD/CMND")]
        [StringLength(12, MinimumLength = 9, ErrorMessage = "CCCD/CMND phải có độ dài từ 9 đến 12 số")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "CCCD/CMND chỉ được chứa ký tự số")]
        public string CCCD { get; set; }

        public string PhuongThucThanhToan { get; set; }
    }
}