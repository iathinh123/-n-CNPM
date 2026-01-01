using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLKS.Models;
using System.Data.Entity;
using System.Net;
using System.Net.Mail;
namespace QLKS.Controllers
{
    public class AdminController : Controller
    {
        QLKHACHSANEntities qldata = new QLKHACHSANEntities();

        // --- HÀM KIỂM TRA QUYỀN (Dùng chung) ---
        private bool KiemTraQuyen(out NGUOIDUNG userSession)
        {
            userSession = Session["nguoi"] as NGUOIDUNG;
            if (userSession == null) return false;
            // CV001: Admin, CV002: Lễ tân, CV003: Kế toán
            if (userSession.MaCV == "CV001" || userSession.MaCV == "CV002" || userSession.MaCV == "CV003")
            {
                return true;
            }
            return false;
        }

        // ==========================================================
        // 1. DASHBOARD & THỐNG KÊ
        // ==========================================================
        public ActionResult Index()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            ViewBag.TongSoPhong = qldata.PHONGs.Count();
            ViewBag.PhongTrong = qldata.PHONGs.Count(p => p.TrangThai == "Trống");
            ViewBag.DonDatPhong = qldata.DATPHONGs.Count();

            var doanhThu = qldata.HOADONs
                                 .Where(h => h.TrangThai == "Đã thanh toán")
                                 .Sum(h => (decimal?)h.TongTien) ?? 0;

            ViewBag.DoanhThu = doanhThu.ToString("#,##0");

            return View();
        }

        [HttpGet]
        public ActionResult DoanhThu(DateTime? tuNgay, DateTime? denNgay, string tuThang, string denThang)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            if (user.MaCV != "CV001" && user.MaCV != "CV003")
            {
                TempData["LoiPhanQuyen"] = "Bạn không có quyền xem Báo cáo doanh thu!";
                return RedirectToAction("Index");
            }

            if (!string.IsNullOrEmpty(tuThang)) tuNgay = DateTime.Parse(tuThang + "-01");
            if (!string.IsNullOrEmpty(denThang))
            {
                var tempDate = DateTime.Parse(denThang + "-01");
                denNgay = tempDate.AddMonths(1).AddDays(-1);
            }

            var query = qldata.HOADONs.Where(h => h.TrangThai == "Đã thanh toán" && h.NgayLapHD != null);

            if (tuNgay != null)
            {
                query = query.Where(h => h.NgayLapHD >= tuNgay);
                ViewBag.TuNgay = tuNgay.Value.ToString("yyyy-MM-dd");
            }

            if (denNgay != null)
            {
                query = query.Where(h => h.NgayLapHD <= denNgay);
                ViewBag.DenNgay = denNgay.Value.ToString("yyyy-MM-dd");
            }

            var danhSachHoaDon = query.ToList();
            var model = new BaoCaoDoanhThuViewModel();

            model.BaoCaoNgay = danhSachHoaDon
                .GroupBy(h => h.NgayLapHD.Value.Date)
                .Select(g => new DoanhThuItem
                {
                    ThoiGian = g.Key.ToString("dd/MM/yyyy"),
                    SoHoaDon = g.Count(),
                    TongTien = g.Sum(h => h.TongTien ?? 0)
                })
                .OrderByDescending(x => x.ThoiGian)
                .ToList();

            model.BaoCaoThang = danhSachHoaDon
                .GroupBy(h => new { h.NgayLapHD.Value.Month, h.NgayLapHD.Value.Year })
                .Select(g => new DoanhThuItem
                {
                    ThoiGian = "Tháng " + g.Key.Month + "/" + g.Key.Year,
                    SoHoaDon = g.Count(),
                    TongTien = g.Sum(h => h.TongTien ?? 0)
                })
                .OrderByDescending(x => x.ThoiGian)
                .ToList();

            return View(model);
        }

        // ==========================================================
        // 2. QUẢN LÝ PHÒNG & LOẠI PHÒNG
        // ==========================================================
        public ActionResult QuanLyPhong()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001" && user.MaCV != "CV002") return RedirectToAction("Index");

            var listPhong = qldata.PHONGs.Include(p => p.LOAIPHONG).OrderBy(p => p.MaPhong).ToList();
            return View(listPhong);
        }

        public ActionResult CapNhatTrangThaiPhong(string id, string trangThai)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            var phong = qldata.PHONGs.FirstOrDefault(p => p.MaPhong == id);
            if (phong != null)
            {
                phong.TrangThai = trangThai;
                qldata.SaveChanges();
                TempData["ThongBao"] = $"Cập nhật phòng {id} thành trạng thái: {trangThai}";
            }
            return RedirectToAction("QuanLyPhong");
        }

        [HttpGet]
        public ActionResult SuaPhong(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001") return RedirectToAction("QuanLyPhong");

            var phong = qldata.PHONGs.Find(id);
            if (phong == null) return HttpNotFound();

            ViewBag.DanhSachLoaiPhong = new SelectList(qldata.LOAIPHONGs, "MaLP", "TenLP", phong.MaLP);
            return View(phong);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaPhong(PHONG model)
        {
            if (ModelState.IsValid)
            {
                var phongCu = qldata.PHONGs.Find(model.MaPhong);
                if (phongCu != null)
                {
                    phongCu.MaLP = model.MaLP;
                    phongCu.Gia = model.Gia;
                    phongCu.GhiChu = model.GhiChu;
                    qldata.SaveChanges();
                    TempData["ThongBao"] = "Cập nhật thông tin phòng thành công!";
                    return RedirectToAction("QuanLyPhong");
                }
            }
            ViewBag.DanhSachLoaiPhong = new SelectList(qldata.LOAIPHONGs, "MaLP", "TenLP", model.MaLP);
            return View(model);
        }

        public ActionResult QuanLyLoaiPhong()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001" && user.MaCV != "CV002") return RedirectToAction("Index");

            var listLoai = qldata.LOAIPHONGs.ToList();
            return View(listLoai);
        }

        [HttpGet]
        public ActionResult ThemLoaiPhong()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001")
            {
                TempData["LoiPhanQuyen"] = "Bạn không có quyền thêm loại phòng!";
                return RedirectToAction("QuanLyLoaiPhong");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemLoaiPhong(LOAIPHONG model)
        {
            var lastLP = qldata.LOAIPHONGs.OrderByDescending(x => x.MaLP).FirstOrDefault();
            string maMoi = "LP001";
            if (lastLP != null)
            {
                try
                {
                    int next = int.Parse(lastLP.MaLP.Substring(2)) + 1;
                    maMoi = "LP" + next.ToString("000");
                }
                catch { maMoi = "LP" + new Random().Next(100, 999); }
            }
            model.MaLP = maMoi;

            if (ModelState.IsValid)
            {
                qldata.LOAIPHONGs.Add(model);
                qldata.SaveChanges();
                return RedirectToAction("QuanLyLoaiPhong");
            }
            return View(model);
        }

        public ActionResult XoaLoaiPhong(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001")
            {
                TempData["LoiPhanQuyen"] = "Bạn không có quyền xóa loại phòng!";
                return RedirectToAction("QuanLyLoaiPhong");
            }
            bool dangSuDung = qldata.PHONGs.Any(p => p.MaLP == id);
            if (dangSuDung)
            {
                TempData["LoiXoa"] = "Không thể xóa! Đang có các phòng thuộc loại này.";
            }
            else
            {
                var lp = qldata.LOAIPHONGs.Find(id);
                if (lp != null)
                {
                    qldata.LOAIPHONGs.Remove(lp);
                    qldata.SaveChanges();
                }
            }
            return RedirectToAction("QuanLyLoaiPhong");
        }

        // ==========================================================
        // 3. QUẢN LÝ MASTER DATA (DỊCH VỤ & PHỤ THU) - [MỚI THÊM]
        // ==========================================================

        // --- A. QUẢN LÝ DỊCH VỤ ---
        public ActionResult QuanLyDichVu()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            var listDV = qldata.DICHVUs.OrderBy(d => d.MaDV).ToList();
            return View(listDV);
        }

        [HttpPost]
        public ActionResult ThemDichVu(string TenDV, decimal GiaDV, string DonVi)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            try
            {
                var dv = new DICHVU();
                var lastDV = qldata.DICHVUs.OrderByDescending(x => x.MaDV).FirstOrDefault();
                string nextID = "DV001";
                if (lastDV != null)
                {
                    string num = lastDV.MaDV.Substring(2);
                    nextID = "DV" + (int.Parse(num) + 1).ToString("000");
                }
                dv.MaDV = nextID;
                dv.TenDV = TenDV;
                dv.GiaDV = GiaDV;
                dv.DonVi = DonVi;

                qldata.DICHVUs.Add(dv);
                qldata.SaveChanges();
                TempData["ThongBao"] = "Thêm dịch vụ thành công!";
            }
            catch (Exception ex) { TempData["Loi"] = "Lỗi: " + ex.Message; }
            return RedirectToAction("QuanLyDichVu");
        }

        public ActionResult XoaDichVu(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            try
            {
                var dv = qldata.DICHVUs.Find(id);
                if (dv != null)
                {
                    qldata.DICHVUs.Remove(dv);
                    qldata.SaveChanges();
                    TempData["ThongBao"] = "Đã xóa dịch vụ " + id;
                }
            }
            catch { TempData["Loi"] = "Không thể xóa vì đã có dữ liệu sử dụng."; }
            return RedirectToAction("QuanLyDichVu");
        }

        [HttpGet]
        public ActionResult SuaDichVu(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            var dv = qldata.DICHVUs.Find(id);
            return View(dv);
        }

        [HttpPost]
        public ActionResult SuaDichVu(DICHVU model)
        {
            var dv = qldata.DICHVUs.Find(model.MaDV);
            if (dv != null)
            {
                dv.TenDV = model.TenDV;
                dv.GiaDV = model.GiaDV;
                dv.DonVi = model.DonVi;
                qldata.SaveChanges();
                TempData["ThongBao"] = "Cập nhật thành công!";
            }
            return RedirectToAction("QuanLyDichVu");
        }

        // --- B. QUẢN LÝ DANH MỤC PHỤ THU ---
        public ActionResult QuanLyPhuThuList()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            var listPT = qldata.PHUTHUs.OrderBy(p => p.MaPT).ToList();
            return View(listPT);
        }

        [HttpPost]
        public ActionResult ThemPhuThuList(string TenPT, decimal GiaPT)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            try
            {
                var pt = new PHUTHU();
                var lastPT = qldata.PHUTHUs.OrderByDescending(x => x.MaPT).FirstOrDefault();
                string nextID = "PT001";
                if (lastPT != null)
                {
                    string num = lastPT.MaPT.Substring(2);
                    nextID = "PT" + (int.Parse(num) + 1).ToString("000");
                }
                pt.MaPT = nextID;
                pt.TenPT = TenPT;
                pt.GiaPT = GiaPT;

                qldata.PHUTHUs.Add(pt);
                qldata.SaveChanges();
                TempData["ThongBao"] = "Thêm loại phụ thu thành công!";
            }
            catch (Exception ex) { TempData["Loi"] = "Lỗi: " + ex.Message; }
            return RedirectToAction("QuanLyPhuThuList");
        }

        public ActionResult XoaPhuThuList(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            try
            {
                var pt = qldata.PHUTHUs.Find(id);
                if (pt != null)
                {
                    qldata.PHUTHUs.Remove(pt);
                    qldata.SaveChanges();
                    TempData["ThongBao"] = "Đã xóa loại phụ thu " + id;
                }
            }
            catch { TempData["Loi"] = "Không thể xóa vì đã sử dụng."; }
            return RedirectToAction("QuanLyPhuThuList");
        }

        [HttpGet]
        public ActionResult SuaPhuThuList(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            var pt = qldata.PHUTHUs.Find(id);
            return View(pt);
        }

        [HttpPost]
        public ActionResult SuaPhuThuList(PHUTHU model)
        {
            var pt = qldata.PHUTHUs.Find(model.MaPT);
            if (pt != null)
            {
                pt.TenPT = model.TenPT;
                pt.GiaPT = model.GiaPT;
                qldata.SaveChanges();
                TempData["ThongBao"] = "Cập nhật thành công!";
            }
            return RedirectToAction("QuanLyPhuThuList");
        }

        // 4. QUẢN LÝ ĐẶT PHÒNG & CHECK-OUT & PHỤ THU (NGHIỆP VỤ)
        public ActionResult QuanLyDatPhong()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            var listDatPhong = qldata.DATPHONGs
                                     .Include(d => d.NGUOIDUNG)
                                     .Include(d => d.PHONG)
                                     .Include("CTHDs")
                                     .OrderByDescending(d => d.NgayNhan)
                                     .ToList();
            return View(listDatPhong);
        }

        [HttpGet]
        public ActionResult QuanLyPhuThu(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (string.IsNullOrEmpty(id)) return RedirectToAction("QuanLyDatPhong");

            var dp = qldata.DATPHONGs.FirstOrDefault(d => d.MaDP == id);
            if (dp == null) return HttpNotFound();

            var listDaCo = qldata.CTPHUTHUs.Where(ct => ct.MaDP == id).ToList();
            ViewBag.ListPhuThu = new SelectList(qldata.PHUTHUs, "MaPT", "TenPT");
            ViewBag.MaDP = id;
            ViewBag.TenKhach = dp.HoTen;
            ViewBag.Phong = dp.MaPhong;

            return View(listDaCo);
        }

        [HttpPost]
        public ActionResult ThemPhuThu(string MaDP, string MaPT, int SoLuong)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            try
            {
                var pt = qldata.PHUTHUs.Find(MaPT);
                if (pt != null)
                {
                    var ctpt = new CTPHUTHU();

                    var lastItem = qldata.CTPHUTHUs.OrderByDescending(x => x.MaCTPT).FirstOrDefault();

                    string nextID = "CP001";
                    if (lastItem != null)
                    {
                        try
                        {
                            string soHienTai = lastItem.MaCTPT.Substring(2);
                            int nextNum = int.Parse(soHienTai) + 1;
                            nextID = "CP" + nextNum.ToString("000");
                        }
                        catch
                        {
                            nextID = "CP" + new Random().Next(100, 999).ToString();
                        }
                    }
                    ctpt.MaCTPT = nextID;

                    ctpt.MaDP = MaDP;
                    ctpt.MaPT = MaPT;
                    ctpt.SoLuong = SoLuong;

                    qldata.CTPHUTHUs.Add(ctpt);
                    qldata.SaveChanges();
                    TempData["ThongBao"] = "Đã thêm phụ thu: " + pt.TenPT;
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                string loiNhan = "";
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        loiNhan += validationError.ErrorMessage + " ";
                    }
                }
                TempData["Loi"] = "Lỗi dữ liệu: " + loiNhan;
            }
            catch (Exception ex)
            {
                TempData["Loi"] = "Lỗi thêm phụ thu: " + ex.Message;
            }

            return RedirectToAction("QuanLyPhuThu", new { id = MaDP });
        }

        public ActionResult XoaPhuThu(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            var item = qldata.CTPHUTHUs.Find(id);
            string maDP = "";
            if (item != null)
            {
                maDP = item.MaDP;
                qldata.CTPHUTHUs.Remove(item);
                qldata.SaveChanges();
                TempData["ThongBao"] = "Đã xóa khoản phụ thu.";
            }
            if (!string.IsNullOrEmpty(maDP)) return RedirectToAction("QuanLyPhuThu", new { id = maDP });
            else return RedirectToAction("QuanLyDatPhong");
        }

        // --- CHECK-OUT ---
        [HttpGet]
        public ActionResult CheckOut(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            var dp = qldata.DATPHONGs.FirstOrDefault(d => d.MaDP == id);
            if (dp == null) return HttpNotFound();

            var model = new CheckOutViewModel
            {
                MaDP = dp.MaDP,
                MaPhong = dp.MaPhong,
                TenKhach = dp.HoTen,
                NgayDen = dp.NgayNhan.Value,
                NgayDi = dp.NgayTra.Value,
                SoDem = dp.SoDem,
                TienPhong = dp.TongTien,
                DaThanhToan = dp.DatCoc ?? 0
            };

            var listSDDV = qldata.SDDICHVUs.Where(sd => sd.MaDP == id).ToList();
            model.DanhSachDichVu = new List<ChiTietDV>();
            decimal tongTienDV = 0;
            foreach (var item in listSDDV)
            {
                var dv = qldata.DICHVUs.FirstOrDefault(d => d.MaDV == item.MaDV);
                if (dv != null)
                {
                    decimal thanhTien = (decimal)dv.GiaDV * (item.SoLuong ?? 0);
                    tongTienDV += thanhTien;
                    model.DanhSachDichVu.Add(new ChiTietDV { TenDV = dv.TenDV, SoLuong = item.SoLuong ?? 0, DonGia = (decimal)dv.GiaDV, ThanhTien = thanhTien });
                }
            }
            model.TienDichVu = tongTienDV;

            var listPhuThu = qldata.CTPHUTHUs.Where(pt => pt.MaDP == id).ToList();
            model.DanhSachPhuThu = new List<ChiTietPT>();
            decimal tongTienPT = 0;
            foreach (var item in listPhuThu)
            {
                var pt = qldata.PHUTHUs.FirstOrDefault(p => p.MaPT == item.MaPT);
                if (pt != null)
                {
                    decimal thanhTien = (decimal)pt.GiaPT * (item.SoLuong ?? 0);
                    tongTienPT += thanhTien;
                    model.DanhSachPhuThu.Add(new ChiTietPT { TenPT = pt.TenPT, SoLuong = item.SoLuong ?? 0, DonGia = (decimal)pt.GiaPT, ThanhTien = thanhTien });
                }
            }
            model.TienPhuThu = tongTienPT;

            model.TongThanhToan = model.TienPhong + model.TienDichVu + model.TienPhuThu;

            return View(model);
        }

        [HttpPost]
        public ActionResult XacNhanCheckOut(string maDP, decimal tongTienCuoiCung)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            try
            {
                var cthd = qldata.CTHDs.FirstOrDefault(ct => ct.MaDP == maDP);

                HOADON hd = null;

                if (cthd != null)
                {
                    hd = qldata.HOADONs.FirstOrDefault(h => h.MaHD == cthd.MaHD);
                }

                if (hd == null)
                {

                    hd = new HOADON();
                    hd.MaHD = "HD" + new Random().Next(10000, 99999).ToString();
                    hd.NgayLapHD = DateTime.Now;

                    hd.TrangThai = "Chưa thanh toán";

                    hd.TongTien = tongTienCuoiCung;
                    qldata.HOADONs.Add(hd);

                    var newCthd = new CTHD();
                    newCthd.MaCTHD = "CT" + new Random().Next(10000, 99999).ToString();
                    newCthd.MaHD = hd.MaHD;
                    newCthd.MaDP = maDP;
                    newCthd.ThanhTien = tongTienCuoiCung;
                    qldata.CTHDs.Add(newCthd);
                }
                else
                {

                    hd.TrangThai = "Đã thanh toán";
                    hd.TongTien = tongTienCuoiCung;
                    hd.NgayLapHD = DateTime.Now;
                    if (cthd != null)
                    {
                        cthd.ThanhTien = tongTienCuoiCung;
                    }
                }
                var dp = qldata.DATPHONGs.FirstOrDefault(d => d.MaDP == maDP);
                if (dp != null)
                {
                    dp.PhuongThucThanhToan = "Đã thanh toán (Hoàn tất)";

                    var phong = qldata.PHONGs.FirstOrDefault(p => p.MaPhong == dp.MaPhong);
                    if (phong != null)
                    {
                        phong.TrangThai = "Chờ dọn dẹp";
                    }
                }

                qldata.SaveChanges();

                TempData["ThongBao"] = "Check-out thành công! Hóa đơn đã chuyển sang trạng thái Đã thanh toán.";

                return RedirectToAction("QuanLyHoaDon");
            }
            catch (Exception ex)
            {
                TempData["Loi"] = "Lỗi check-out: " + ex.Message;
                return RedirectToAction("CheckOut", new { id = maDP });
            }
        }

        // 5. QUẢN LÝ NHÂN SỰ & KHÁCH HÀNG & HÓA ĐƠN
        public ActionResult QuanLyNguoiDung()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001") return RedirectToAction("Index");

            var listNhanVien = qldata.NGUOIDUNGs.Include(u => u.CHUCVU).Where(u => u.MaCV != "CV004").OrderBy(u => u.MaCV).ToList();
            return View(listNhanVien);
        }

        [HttpGet]
        public ActionResult ThemNguoiDung()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001") return RedirectToAction("Index");
            var listChucVu = qldata.CHUCVUs.Where(x => x.MaCV != "CV004").ToList();
            ViewBag.MaCV = new SelectList(listChucVu, "MaCV", "TenCV");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemNguoiDung(NGUOIDUNG model)
        {
            if (qldata.NGUOIDUNGs.Any(x => x.TenTK == model.TenTK))
            {
                ModelState.AddModelError("TenTK", "Tên đăng nhập này đã tồn tại!");
                ViewBag.MaCV = new SelectList(qldata.CHUCVUs.Where(x => x.MaCV != "CV004"), "MaCV", "TenCV", model.MaCV);
                return View(model);
            }

            var lastUser = qldata.NGUOIDUNGs.OrderByDescending(x => x.MaTK).FirstOrDefault();
            string maMoi = "TK001";
            if (lastUser != null)
            {
                try
                {
                    int next = int.Parse(lastUser.MaTK.Substring(2)) + 1;
                    maMoi = "TK" + next.ToString("000");
                }
                catch { maMoi = "TK" + new Random().Next(100, 999); }
            }
            model.MaTK = maMoi;

            if (ModelState.IsValid)
            {
                qldata.NGUOIDUNGs.Add(model);
                qldata.SaveChanges();
                TempData["ThongBao"] = "Thêm nhân sự thành công!";
                return RedirectToAction("QuanLyNguoiDung");
            }
            ViewBag.MaCV = new SelectList(qldata.CHUCVUs.Where(x => x.MaCV != "CV004"), "MaCV", "TenCV", model.MaCV);
            return View(model);
        }

        [HttpGet]
        public ActionResult SuaNguoiDung(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001") return RedirectToAction("Index");
            var nhanSu = qldata.NGUOIDUNGs.Find(id);
            if (nhanSu == null) return HttpNotFound();
            ViewBag.MaCV = new SelectList(qldata.CHUCVUs.Where(x => x.MaCV != "CV004"), "MaCV", "TenCV", nhanSu.MaCV);
            return View(nhanSu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaNguoiDung(NGUOIDUNG model)
        {
            var nhanSuCu = qldata.NGUOIDUNGs.Find(model.MaTK);
            var checkTrung = qldata.NGUOIDUNGs.FirstOrDefault(x => x.TenTK == model.TenTK && x.MaTK != model.MaTK);
            if (checkTrung != null) ModelState.AddModelError("TenTK", "Tên đăng nhập đã được sử dụng.");

            if (ModelState.IsValid && nhanSuCu != null)
            {
                nhanSuCu.TenTK = model.TenTK;
                nhanSuCu.HoTen = model.HoTen;
                nhanSuCu.SDT = model.SDT;
                nhanSuCu.Gmail = model.Gmail;
                nhanSuCu.MaCV = model.MaCV;
                nhanSuCu.DiaChi = model.DiaChi;
                nhanSuCu.CCCD = model.CCCD;
                nhanSuCu.GioiTinh = model.GioiTinh;
                nhanSuCu.NgaySinh = model.NgaySinh;
                if (!string.IsNullOrEmpty(model.MatKhau)) nhanSuCu.MatKhau = model.MatKhau;

                qldata.SaveChanges();
                TempData["ThongBao"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("QuanLyNguoiDung");
            }
            ViewBag.MaCV = new SelectList(qldata.CHUCVUs.Where(x => x.MaCV != "CV004"), "MaCV", "TenCV", model.MaCV);
            return View(model);
        }

        public ActionResult XoaNguoiDung(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001") return RedirectToAction("Index");
            if (user.MaTK == id) { TempData["LoiXoa"] = "Bạn không thể xóa tài khoản đang đăng nhập!"; return RedirectToAction("QuanLyNguoiDung"); }

            try
            {
                var ns = qldata.NGUOIDUNGs.Find(id);
                if (ns != null)
                {
                    qldata.NGUOIDUNGs.Remove(ns);
                    qldata.SaveChanges();
                    TempData["ThongBao"] = "Đã xóa nhân sự thành công.";
                }
            }
            catch { TempData["LoiXoa"] = "Không thể xóa! Tài khoản này đang dính líu đến dữ liệu."; }
            return RedirectToAction("QuanLyNguoiDung");
        }

        public ActionResult QuanLyKhachHang()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001" && user.MaCV != "CV002") return RedirectToAction("Index");
            var listKhach = qldata.NGUOIDUNGs.Include(u => u.CHUCVU).Where(u => u.MaCV == "CV004").ToList();
            return View(listKhach);
        }

        public ActionResult LichSuKhachHang(string id)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            var history = qldata.DATPHONGs.Where(dp => dp.MaTK == id).OrderByDescending(d => d.NgayNhan).ToList();
            ViewBag.TenKhach = qldata.NGUOIDUNGs.Find(id)?.HoTen;
            return View(history);
        }

        public ActionResult QuanLyHoaDon()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            var listHD = qldata.HOADONs.Include("CTHDs").Include("CTHDs.DATPHONG").OrderByDescending(h => h.NgayLapHD).ToList();
            return View(listHD);
        }

        public ActionResult DanhSachNewsletter()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001" && user.MaCV != "CV002") return RedirectToAction("Index");
            var listEmail = qldata.KHACHHANG_NHANTIN.OrderByDescending(x => x.NgayDangKy).ToList();
            return View(listEmail);
        }

        public ActionResult XoaNewsletter(string email)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (user.MaCV != "CV001") return RedirectToAction("DanhSachNewsletter");
            var item = qldata.KHACHHANG_NHANTIN.Find(email);
            if (item != null)
            {
                qldata.KHACHHANG_NHANTIN.Remove(item);
                qldata.SaveChanges();
                TempData["ThongBao"] = "Đã xóa email thành công!";
            }
            return RedirectToAction("DanhSachNewsletter");
        }

        // --- AUTH ---
        public ActionResult Login()
        {
            var user = Session["nguoi"] as NGUOIDUNG;
            if (user != null && (user.MaCV == "CV001" || user.MaCV == "CV002")) return RedirectToAction("Index", "Admin");
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = qldata.NGUOIDUNGs.FirstOrDefault(u => u.TenTK == username && u.MatKhau == password);
            if (user != null)
            {
                if (user.MaCV == "CV001" || user.MaCV == "CV002" || user.MaCV == "CV003")
                {
                    Session["nguoi"] = user;
                    return RedirectToAction("Index", "Admin");
                }
                else if (user.MaCV == "CV004") ViewBag.ThongBao = "Tài khoản Khách hàng không thể truy cập trang Quản trị!";
                else ViewBag.ThongBao = "Quyền truy cập không hợp lệ!";
            }
            else ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        [HttpGet]
        public ActionResult ThemPhong()
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            if (user.MaCV != "CV001")
            {
                TempData["LoiPhanQuyen"] = "Bạn không có quyền thêm phòng mới!";
                return RedirectToAction("QuanLyPhong");
            }

            ViewBag.DanhSachLoaiPhong = new SelectList(qldata.LOAIPHONGs, "MaLP", "TenLP");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemPhong(PHONG model)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");
            if (qldata.PHONGs.Any(x => x.MaPhong == model.MaPhong))
            {
                ModelState.AddModelError("MaPhong", "Mã phòng này đã tồn tại! Vui lòng chọn mã khác.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    model.TrangThai = "Trống";
                    qldata.PHONGs.Add(model);
                    qldata.SaveChanges();

                    TempData["ThongBao"] = "Thêm phòng " + model.MaPhong + " thành công!";
                    return RedirectToAction("QuanLyPhong");
                }
                catch (Exception ex)
                {
                    TempData["Loi"] = "Có lỗi xảy ra: " + ex.Message;
                }
            }
            ViewBag.DanhSachLoaiPhong = new SelectList(qldata.LOAIPHONGs, "MaLP", "TenLP", model.MaLP);
            return View(model);
        }

        [HttpGet]
        public ActionResult GuiEmail(string emailNhan)
        {
            NGUOIDUNG user;
            if (!KiemTraQuyen(out user)) return RedirectToAction("Login", "Admin");

            ViewBag.EmailNhan = emailNhan;
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult GuiEmail(string emailNhan, string tieuDe, string noiDung)
        {
            try
            {
                var fromEmail = "dogiathinh192@gmail.com";
                var fromPassword = "lcwl xvpu fdun ohsi";

                var message = new MailMessage();
                message.From = new MailAddress(fromEmail, "The Imperial Hotel");
                message.To.Add(new MailAddress(emailNhan));
                message.Subject = tieuDe;
                message.Body = noiDung;
                message.IsBodyHtml = true;

                var smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);

                smtp.Send(message);

                TempData["ThongBao"] = "Đã gửi email thành công tới " + emailNhan;
                return RedirectToAction("DanhSachNewsletter");
            }
            catch (Exception ex)
            {
                ViewBag.Loi = "Gửi thất bại: " + ex.Message;
                ViewBag.EmailNhan = emailNhan;
                return View();
            }
        }

        public ActionResult DangXuat()
        {
            Session["nguoi"] = null;
            return RedirectToAction("Login", "Admin");
        }
    }
}