using QLKS.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using QLKS.Models;
namespace QLKS.Models
{
    public class BookingPhongs
    {
        public string MaPhong { get; set; }
        public string TenPhong { get; set; }

        [Required]
        public decimal Gia { get; set; }

        [Required]
        public DateTime? NgayNhan { get; set; }

        [Required]
        public DateTime? NgayTra { get; set; }

        [Required]
        public int SoLuongPhong { get; set; }

        public int SoDem { get; set; }
        public decimal TongTien { get; set; }
        public decimal DatCoc { get; set; }
        public List<string> DichVuDaChon { get; set; }
        public decimal TienDichVu { get; set; }
    }
}