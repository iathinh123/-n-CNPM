using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLKS.Models
{
    public class DoanhThuItem
    {
        public string ThoiGian { get; set; } // Ngày 20/10 hoặc Tháng 10/2025
        public decimal TongTien { get; set; }
        public int SoHoaDon { get; set; }
    }
    public class BaoCaoDoanhThuViewModel
    {
        public List<DoanhThuItem> BaoCaoNgay { get; set; }
        public List<DoanhThuItem> BaoCaoThang { get; set; }
    }
}