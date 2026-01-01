using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLKS.Models
{
    public class CheckOutViewModel
    {
        public string MaDP { get; set; }
        public string MaPhong { get; set; }
        public string TenKhach { get; set; }
        public DateTime NgayDen { get; set; }
        public DateTime NgayDi { get; set; }
        public int SoDem { get; set; }

        public decimal TienPhong { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal TienPhuThu { get; set; }
        public decimal DaThanhToan { get; set; }
        public decimal TongThanhToan { get; set; }

        public List<ChiTietDV> DanhSachDichVu { get; set; }
        public List<ChiTietPT> DanhSachPhuThu { get; set; }
    }
    public class ChiTietDV
    {
        public string TenDV { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class ChiTietPT
    {
        public string TenPT { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }
}