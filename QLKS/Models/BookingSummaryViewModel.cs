using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace QLKS.Models
{
    public class BookingSummaryViewModel
    {
        public string MaDP { get; set; }
        public string MaPhong { get; set; }
        public decimal Gia { get; set; }

        public DateTime NgayNhan { get; set; }
        public DateTime NgayTra { get; set; }
        public int SoDem { get; set; }
        public int SoPhong { get; set; }

        public string HoTen { get; set; }
        public string Gmail { get; set; }
        public string SDT { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số CCCD/CMND")]
        [StringLength(12, MinimumLength = 9, ErrorMessage = "CCCD/CMND phải có độ dài từ 9 đến 12 số")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "CCCD/CMND chỉ được chứa ký tự số")]
        public string CCCD { get; set; }

        public decimal TongTien { get; set; }
        public decimal DatCoc { get; set; }
        public string PhuongThucThanhToan { get; set; }
    }
}