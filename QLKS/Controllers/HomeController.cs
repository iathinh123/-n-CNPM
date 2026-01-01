using Google.Apis.Auth;
using QLKS.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
namespace QLKS.Controllers
{
    public class HomeController : Controller
    {
        QLKHACHSANEntities qldata = new QLKHACHSANEntities();
        //-------------------Header-----------------------------
        public ActionResult Index()
        {
            var rooms = qldata.PHONGs.Include(p => p.LOAIPHONG).ToList();
            return View(rooms);
        }

        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(NGUOIDUNG nguoi)
        {
            try
            {
                nguoi.MaCV = "CV004";

                int count = qldata.NGUOIDUNGs.Count() + 1;
                nguoi.MaTK = "TK" + count.ToString("000");
                while (qldata.NGUOIDUNGs.Any(x => x.MaTK == nguoi.MaTK))
                {
                    count++;
                    nguoi.MaTK = "TK" + count.ToString("000");
                }

                if (qldata.NGUOIDUNGs.Any(x => x.TenTK == nguoi.TenTK))
                {
                    ModelState.AddModelError("TenTK", "Tên đăng nhập này đã có người dùng.");
                }

                if (ModelState.IsValid)
                {
                    qldata.NGUOIDUNGs.Add(nguoi);
                    qldata.SaveChanges();
                    TempData["ThongBao"] = "Đăng ký thành công!";
                    return RedirectToAction("DangNhap");
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        ModelState.AddModelError(validationError.PropertyName, validationError.ErrorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi đăng ký: " + ex.Message);
            }

            return View(nguoi);
        }

        public ActionResult DangNhap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DangNhap(string txtName, string txtPass, string returnUrl)
        {
            var nguoi = qldata.NGUOIDUNGs.FirstOrDefault(k =>
            (k.TenTK == txtName || k.Gmail == txtName) && k.MatKhau == txtPass);

            if (nguoi != null)
            {
                Session["nguoi"] = nguoi;
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ThongBao = "Tên đăng nhập/Email hoặc mật khẩu không đúng!";
            return View();
        }

        public ActionResult DangXuat()
        {
            Session["nguoi"] = null;
            return RedirectToAction("DangNhap", "Home");
        }

        public ActionResult Room()
        {
            var listLoaiPhong = qldata.LOAIPHONGs.Include("PHONGs").ToList();

            return View(listLoaiPhong);
        }

        public ActionResult Blog()
        {
            var blogList = new List<BlogPost>
    {
        new BlogPost
        {
            Id = 1,
            Title = "Top 10 địa điểm du lịch nhất định phải đến mùa hè này",
            ImageUrl = "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=500",
            Summary = "Khám phá những bãi biển tuyệt đẹp và những ngọn núi hùng vĩ...",
            Author = "Admin",
            Date = DateTime.Now.AddDays(-2)
        },
        new BlogPost
        {
            Id = 2,
            Title = "Kinh nghiệm đặt phòng khách sạn giá rẻ",
            ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=500",
            Summary = "Bí quyết săn deal khách sạn 5 sao với giá cực hời mà ít người biết...",
            Author = "Le My Nhi",
            Date = DateTime.Now.AddDays(-5)
        },
        new BlogPost
        {
            Id = 3,
            Title = "Ẩm thực địa phương: Ăn gì khi đến Đà Nẵng?",
            ImageUrl = "https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=500",
            Summary = "Danh sách các quán ăn ngon bổ rẻ được người bản địa yêu thích...",
            Author = "Tran Thi Lan",
            Date = DateTime.Now.AddDays(-10)
        }
    };

            return View(blogList);
        }

        public ActionResult BlogDetail(int id)
        {
            ViewBag.Id = id;
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
        //---------------------------Footer-----------------------
        [HttpPost]
        public ActionResult SubscribeNewsletter(string Gmail)
        {
            var checkEmail = qldata.KHACHHANG_NHANTIN.FirstOrDefault(x => x.Gmail == Gmail);

            if (checkEmail != null)
            {
                TempData["NewsletterMsg"] = "Email này đã được đăng ký trước đó rồi!";
            }
            else
            {
                var moi = new KHACHHANG_NHANTIN();
                moi.Gmail = Gmail;
                moi.NgayDangKy = DateTime.Now;
                try
                {
                    qldata.KHACHHANG_NHANTIN.Add(moi);
                    qldata.SaveChanges();

                    TempData["NewsletterMsg"] = "Cảm ơn bạn! Email " + Gmail + " đã được lưu vào hệ thống.";
                }
                catch (Exception)
                {
                    TempData["NewsletterMsg"] = "Có lỗi xảy ra khi lưu email. Vui lòng thử lại.";
                }
            }

            return Redirect(Request.UrlReferrer.ToString());
        }
        public ActionResult QuenMatKhau()
        {
            return View();
        }

        [HttpPost]
        public ActionResult QuenMatKhau(string txtName)
        {
            var nguoi = qldata.NGUOIDUNGs.FirstOrDefault(x => x.TenTK == txtName);

            if (nguoi == null)
            {
                ViewBag.ThongBao = "Tên đăng nhập không tồn tại!";
                return View();
            }

            if (string.IsNullOrEmpty(nguoi.Gmail))
            {
                ViewBag.ThongBao = "Tài khoản này chưa đăng ký Email, không thể lấy lại mật khẩu!";
                return View();
            }

            Random rnd = new Random();
            string code = rnd.Next(100000, 999999).ToString();

            Session["ResetCode"] = code;
            Session["ResetUser"] = txtName;

            string subject = "Mã xác nhận quên mật khẩu - The Imperial Hotel";
            string body = "Chào " + nguoi.HoTen + ",<br/><br/>" +
                          "Mã xác nhận của bạn là: <b style='color:red; font-size:20px'>" + code + "</b><br/>" +
                          "Vui lòng không chia sẻ mã này cho bất kỳ ai.";

            try
            {
                GuiEmail(nguoi.Gmail, subject, body);

                TempData["SuccessMessage"] = "Mã xác nhận đã được gửi vào Email: " + nguoi.Gmail;
                return RedirectToAction("NhapMaXacNhan");
            }
            catch (Exception ex)
            {
                ViewBag.ThongBao = "Lỗi gửi mail: " + ex.Message;
                return View();
            }
        }

        public ActionResult NhapMaXacNhan()
        {
            return View();
        }

        [HttpPost]
        public ActionResult NhapMaXacNhan(string code)
        {
            string savedCode = Session["ResetCode"]?.ToString();

            if (savedCode == null || code != savedCode)
            {
                ViewBag.ThongBao = "Mã xác nhận không đúng!";
                return View();
            }

            return RedirectToAction("DatLaiMatKhau");
        }

        public void GuiEmail(string toEmail, string subject, string content)
        {
            var fromEmail = "dogiathinh192@gmail.com";
            var fromPassword = "lcwl xvpu fdun ohsi";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromEmail, fromPassword)
            };

            var message = new MailMessage(fromEmail, toEmail);
            message.Subject = subject;
            message.Body = content;
            message.IsBodyHtml = true;

            smtp.Send(message);
        }

        public ActionResult DatLaiMatKhau()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DatLaiMatKhau(string newPass)
        {
            string name = Session["ResetUser"]?.ToString();

            var nguoi = qldata.NGUOIDUNGs.FirstOrDefault(k => k.TenTK == name);

            if (nguoi != null)
            {
                nguoi.MatKhau = newPass;
                qldata.SaveChanges();
            }
            Session["ResetUser"] = null;
            Session["ResetCode"] = null;

            return RedirectToAction("DangNhap");
        }

        public ActionResult GioiThieu()
        {
            return View();
        }
        public ActionResult About()
        {
            return View();
        }
        //----------------------MENU---------------------------
        [HttpGet]
        public ActionResult EditProfile()
        {
            if (Session["nguoi"] == null)
            {
                return RedirectToAction("DangNhap");
            }
            var userSession = (QLKS.Models.NGUOIDUNG)Session["nguoi"];
            var user = qldata.NGUOIDUNGs.FirstOrDefault(u => u.MaTK == userSession.MaTK);

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(QLKS.Models.NGUOIDUNG model)
        {
            var existingUserWithNewTenTK = qldata.NGUOIDUNGs.FirstOrDefault(u => u.TenTK == model.TenTK && u.MaTK != model.MaTK);
            if (existingUserWithNewTenTK != null)
            {
                ViewBag.ThongBao = "Tên này đã được dùng. Hãy dùng tên khác";
                return View(model);
            }

            var userUpdate = qldata.NGUOIDUNGs.FirstOrDefault(u => u.MaTK == model.MaTK);

            if (userUpdate != null)
            {
                userUpdate.TenTK = model.TenTK;
                userUpdate.Gmail = model.Gmail;
                if (!string.IsNullOrEmpty(model.MatKhau))
                {
                    userUpdate.MatKhau = model.MatKhau;
                }

                qldata.SaveChanges();
                Session["nguoi"] = userUpdate;
                ViewBag.ThongBao = "Cập nhật thành công!";
            }
            else
            {
                ViewBag.ThongBao = "Không tìm thấy tài khoản của bạn!";
            }

            return View(userUpdate);
        }

        public ActionResult Location()
        {
            return View();
        }

        public ActionResult HelpAndSupport()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HelpAndSupport(string name, string email, string message)
        {
            TempData["Message"] = "Thanks for your contact! We'll respond to you as soon as possible!";
            return RedirectToAction("HelpAndSupport");
        }

        public ActionResult Notification()
        {
            if (Session["nguoi"] == null)
            {
                return RedirectToAction("DangNhap");
            }

            var user = (NGUOIDUNG)Session["nguoi"];
            var listDatPhong = qldata.DATPHONGs
                                     .Where(dp => dp.MaTK == user.MaTK)
                                     .OrderByDescending(dp => dp.NgayNhan)
                                     .ToList();

            ViewBag.WelcomeMsg = "Welcome " + user.HoTen + " to The Imperial Hotel!";

            return View(listDatPhong);
        }

        public ActionResult RateUs()
        {
            if (Session["nguoi"] == null)
            {
                return RedirectToAction("DangNhap");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RateUs(int rating, string comment)
        {
            TempData["SuccessMessage"] = "Thank you for rating us " + rating + " stars! Your respond is very important for our operating";
            return RedirectToAction("RateUs");
        }


        //-----------------PHONG--------------------------
        public ActionResult DanhSachPhong(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction("Index");
            }
            var listPhong = qldata.PHONGs.Where(p => p.MaLP == id).ToList();
            var tenLoai = qldata.LOAIPHONGs.FirstOrDefault(lp => lp.MaLP == id)?.TenLP;
            ViewBag.TenLoaiPhong = tenLoai;

            return View(listPhong);
        }

        public ActionResult ChiTietPhong(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");
            var phong = qldata.PHONGs.Include("LOAIPHONG").FirstOrDefault(p => p.MaPhong == id.Trim());

            if (phong == null) return HttpNotFound();
            if (phong.LOAIPHONG != null)
            {
                string sql = @"SELECT d.* FROM DICHVU d
                       JOIN LOAIPHONG_DICHVU ld ON d.MaDV = ld.MaDV
                       WHERE ld.MaLP = @p0";
                ViewBag.DichVuDiKem = qldata.Database.SqlQuery<QLKS.Models.DICHVU>(sql, phong.MaLP).ToList();
            }
            else
            {
                ViewBag.DichVuDiKem = new List<QLKS.Models.DICHVU>();
            }

            return View(phong);
        }


        //-------------------GIOI THIEU DICH VU----------------------
        public ActionResult DichVu_NhaHang()
        {
            return View();
        }

        public ActionResult DichVu_Spa()
        {
            return View();
        }

        public ActionResult DichVu_Gym()
        {
            return View();
        }

        //--------------------------BOOKING----------------------
        public ActionResult BookNow()
        {
            return View(new List<PHONG>());
        }

        [HttpPost]
        public ActionResult BookNow(DateTime? checkIn, DateTime? checkOut)
        {
            if (checkIn == null || checkOut == null)
            {
                ViewBag.Error = "Please choose check-in date and check-out date";
                return View(new List<PHONG>());
            }
            if (checkIn >= checkOut)
            {
                ViewBag.Error = "The check-out date must be later than the check-in date.";
                return View(new List<PHONG>());
            }
            if (checkIn < DateTime.Today)
            {
                ViewBag.Error = "The check-in date must be later than today";
                return View(new List<PHONG>());
            }

            var phongDaDat = qldata.DATPHONGs
                .Where(dp => dp.NgayNhan <= checkOut && dp.NgayTra >= checkIn)
                .Select(dp => dp.MaPhong)
                .ToList();
            var allPhongs = qldata.PHONGs.ToList();

            var phongTrong = allPhongs.Where(p =>
            p.MaPhong != null &&
            !phongDaDat.Contains(p.MaPhong.Trim()) &&
            (p.TrangThai ?? "") != "Bảo trì" &&
            (p.TrangThai ?? "") != "Đã đặt").ToList();

            ViewBag.CheckIn = checkIn.Value.ToString("yyyy-MM-dd");
            ViewBag.CheckOut = checkOut.Value.ToString("yyyy-MM-dd");

            return View(phongTrong);
        }

        [HttpGet]
        public ActionResult DatPhong(string maPhong)
        {
            if (String.IsNullOrEmpty(maPhong)) return RedirectToAction("Index");

            var phong = qldata.PHONGs.FirstOrDefault(p => p.MaPhong == maPhong);
            if (phong == null) return RedirectToAction("Index");
            string sqlIncluded = "SELECT MaDV FROM LOAIPHONG_DICHVU WHERE MaLP = @p0";
            var includedMaDVs = qldata.Database.SqlQuery<string>(sqlIncluded, phong.MaLP).ToList();
            includedMaDVs = includedMaDVs.Select(x => x.Trim()).ToList();
            var listOptionalServices = qldata.DICHVUs.ToList()
                                             .Where(dv => !includedMaDVs.Contains(dv.MaDV.Trim()))
                                             .ToList();
            ViewBag.ListDichVu = listOptionalServices;

            BookingPhongs model = new BookingPhongs
            {
                MaPhong = phong.MaPhong,
                TenPhong = "Room " + phong.MaPhong,
                Gia = (decimal)phong.Gia,
                NgayNhan = DateTime.Today.AddDays(1),
                NgayTra = DateTime.Today.AddDays(2),
                SoLuongPhong = 1,
                DichVuDaChon = new List<string>()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatPhong(BookingPhongs model)
        {
            if (Session["nguoi"] == null)
            {
                TempData["RequireLogin"] = "You must log in to continue";
                return RedirectToAction("DangNhap", "Home");
            }

            if (model.NgayNhan >= model.NgayTra)
                ModelState.AddModelError("", "Ngày trả phải lớn hơn ngày nhận");

            int soDem = (model.NgayTra.Value - model.NgayNhan.Value).Days;
            if (soDem <= 0) soDem = 1;

            model.SoDem = soDem;
            decimal tienPhong = model.SoDem * model.Gia * model.SoLuongPhong;
            decimal tienDichVu = 0;
            if (model.DichVuDaChon != null)
            {
                foreach (var maDV in model.DichVuDaChon)
                {
                    var dv = qldata.DICHVUs.Find(maDV);
                    if (dv != null)
                    {
                        tienDichVu += (decimal)dv.GiaDV;
                    }
                }
            }

            model.TienDichVu = tienDichVu;
            model.TongTien = tienPhong + tienDichVu;
            model.DatCoc = model.TongTien * 0.3m;
            Session["DichVuDaChon"] = model.DichVuDaChon;
            Session["Step1"] = model;

            return RedirectToAction("XacNhanThongTin");
        }

        [HttpGet]
        public ActionResult XacNhanThongTin()
        {
            var step1 = Session["Step1"] as BookingPhongs;
            var user = Session["nguoi"] as NGUOIDUNG;

            if (step1 == null || user == null)
            {
                return RedirectToAction("Index");
            }

            var model = new BookingPhongs2
            {
                MaPhong = step1.MaPhong,
                TenPhong = step1.TenPhong,
                NgayNhan = step1.NgayNhan,
                NgayTra = step1.NgayTra,
                SoDem = step1.SoDem,
                TongTien = step1.TongTien,
                DatCoc = step1.DatCoc,
                HoTen = user.HoTen,
                Gmail = user.Gmail,
                SDT = user.SDT
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanThongTin(BookingPhongs2 model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = Session["nguoi"] as NGUOIDUNG;
            var step1 = Session["Step1"] as BookingPhongs;
            if (user == null || step1 == null) return RedirectToAction("Index");

            var dp = new DATPHONG
            {
                MaTK = user.MaTK,
                MaPhong = step1.MaPhong,
                NgayNhan = step1.NgayNhan ?? DateTime.Now,
                NgayTra = step1.NgayTra ?? DateTime.Now,
                SoDem = step1.SoDem,
                TongTien = step1.TongTien,
                DatCoc = step1.DatCoc,
                SoPhong = step1.SoLuongPhong,
                SoKhach = 1,
                HoTen = model.HoTen,
                Gmail = model.Gmail,
                SDT = model.SDT,
                CCCD = model.CCCD,

                PhuongThucThanhToan = string.IsNullOrEmpty(model.PhuongThucThanhToan)
                    ? "Pay at the reception" : model.PhuongThucThanhToan
            };

            Session["BookingPending"] = dp;
            Session.Remove("Step1");
            return RedirectToAction("BookingSummary");
        }

        public ActionResult BookingSummary(string id)
        {
            var dp = Session["BookingPending"] as DATPHONG;
            if (dp == null) return RedirectToAction("Index");

            var phong = qldata.PHONGs.FirstOrDefault(p => p.MaPhong == dp.MaPhong);
            var listSelectedDV = Session["DichVuDaChon"] as List<string>;
            List<DICHVU> dichVuHienThi = new List<DICHVU>();
            decimal tienDichVu = 0;

            if (listSelectedDV != null)
            {
                foreach (var ma in listSelectedDV)
                {
                    var dv = qldata.DICHVUs.Find(ma);
                    if (dv != null)
                    {
                        dichVuHienThi.Add(dv);
                        tienDichVu += (decimal)dv.GiaDV;
                    }
                }
            }
            ViewBag.ListDichVu = dichVuHienThi;
            ViewBag.TienDichVu = tienDichVu;

            var model = new BookingSummaryViewModel
            {
                MaDP = "Waiting...",
                MaPhong = dp.MaPhong,
                Gia = phong?.Gia ?? 0,
                NgayNhan = dp.NgayNhan ?? DateTime.Now,
                NgayTra = dp.NgayTra ?? DateTime.Now,
                SoDem = dp.SoDem,
                SoPhong = dp.SoPhong,
                HoTen = dp.HoTen,
                Gmail = dp.Gmail,
                SDT = dp.SDT,
                CCCD = dp.CCCD,
                TongTien = dp.TongTien,
                DatCoc = dp.DatCoc ?? 0,
                PhuongThucThanhToan = dp.PhuongThucThanhToan
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanThanhToan(BookingSummaryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction("BookingSummary");
            }
            if (model == null)
            {
                TempData["Error"] = "Dữ liệu đặt phòng không hợp lệ.";
                return RedirectToAction("BookingSummary");
            }

            try
            {
                var user = Session["nguoi"] as NGUOIDUNG;

                var dp = new DATPHONG
                {
                    MaTK = user != null ? user.MaTK : null,
                    MaPhong = model.MaPhong,
                    NgayNhan = model.NgayNhan,
                    NgayTra = model.NgayTra,
                    SoDem = model.SoDem,
                    SoPhong = model.SoPhong,
                    HoTen = model.HoTen,
                    Gmail = model.Gmail,
                    SDT = model.SDT,
                    CCCD = model.CCCD,
                    TongTien = model.TongTien,
                    DatCoc = model.DatCoc,
                    PhuongThucThanhToan = model.PhuongThucThanhToan,
                };

                dp.MaDP = SinhMaDP();
                qldata.DATPHONGs.Add(dp);

                var listSelectedDV = Session["DichVuDaChon"] as List<string>;

                Random rand = new Random();
                List<string> generatedIDs = new List<string>();

                if (listSelectedDV != null && listSelectedDV.Count > 0)
                {
                    foreach (var maDV in listSelectedDV)
                    {
                        var sddv = new SDDICHVU();

                        string newID;
                        do
                        {
                            newID = "SD" + rand.Next(100, 999).ToString();
                        }
                        while (qldata.SDDICHVUs.Any(x => x.MaSDDV == newID) || generatedIDs.Contains(newID));

                        generatedIDs.Add(newID);

                        sddv.MaSDDV = newID;
                        sddv.MaDP = dp.MaDP;
                        sddv.MaDV = maDV;
                        sddv.SoLuong = 1;

                        qldata.SDDICHVUs.Add(sddv);
                    }
                }

                var hd = new HOADON();
                hd.MaHD = SinhMaHD();
                hd.NgayLapHD = DateTime.Now;
                hd.TongTien = dp.TongTien;
                hd.TrangThai = "Chưa thanh toán";

                qldata.HOADONs.Add(hd);

                var cthd = new CTHD();
                cthd.MaCTHD = SinhMaCTHD();
                cthd.MaHD = hd.MaHD;
                cthd.MaDP = dp.MaDP;
                cthd.ThanhTien = dp.TongTien;
                qldata.CTHDs.Add(cthd);

                var phongCanSua = qldata.PHONGs.FirstOrDefault(p => p.MaPhong == model.MaPhong);
                if (phongCanSua != null)
                {
                    phongCanSua.TrangThai = "Đã đặt";
                }

                qldata.SaveChanges();

                Session.Remove("BookingPending");
                Session.Remove("DichVuDaChon");
                Session.Remove("Step1");

                return RedirectToAction("PaymentSuccess", new { id = dp.MaDP });
            }
            catch (Exception ex)
            {
                string loiChiTiet = ex.Message;

                if (ex.InnerException != null)
                {
                    loiChiTiet = ex.InnerException.Message;
                    if (ex.InnerException.InnerException != null)
                    {
                        loiChiTiet = ex.InnerException.InnerException.Message;
                    }
                }

                TempData["Error"] = "Lỗi Database: " + loiChiTiet;

                return View("BookingSummary", model);
            }
        }

        public ActionResult PaymentSuccess(string id)
        {
            var user = Session["nguoi"] as NGUOIDUNG;
            ViewBag.HoTen = user != null ? user.HoTen : "Customer";
            ViewBag.MaDP = id;

            return View();
        }

        public ActionResult BookingTicket(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");
            var dp = qldata.DATPHONGs
                           .Include(d => d.PHONG)
                           .Include(d => d.PHONG.LOAIPHONG)
                           .Include("SDDICHVUs")
                           .Include("SDDICHVUs.DICHVU")
                           .FirstOrDefault(x => x.MaDP == id);

            if (dp == null) return HttpNotFound();

            return View(dp);
        }

        public ActionResult ThongTinVe(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            var dp = qldata.DATPHONGs
                      .Include(d => d.PHONG)
                      .Include(d => d.PHONG.LOAIPHONG)
                      .Include("SDDICHVUs")
                      .Include("SDDICHVUs.DICHVU")
                      .FirstOrDefault(x => x.MaDP == id);

            if (dp == null) return HttpNotFound();

            return View(dp);
        }

        public async Task<ActionResult> GoogleLogin(string credential)
        {
            if (string.IsNullOrEmpty(credential)) return RedirectToAction("DangNhap");

            try
            {
                var clientId = "561588031658-o3k9k84s5jvhg2estaj8c61rpqaakvcj.apps.googleusercontent.com";

                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new List<string> { clientId }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(credential, settings);

                var email = payload.Email;
                var ten = payload.Name;
                var anh = payload.Picture;

                var user = qldata.NGUOIDUNGs.FirstOrDefault(u => u.Gmail == email);
                if (user == null)
                {
                    user = new NGUOIDUNG();
                    user.MaTK = "TK" + new Random().Next(100, 999).ToString();

                    user.TenTK = email.Split('@')[0];
                    if (user.TenTK.Length > 20) user.TenTK = user.TenTK.Substring(0, 20);

                    user.MatKhau = "Google123";
                    user.HoTen = ten;
                    user.Gmail = email;
                    user.MaCV = "CV004";
                    user.DiaChi = "Cập nhật sau";
                    user.SDT = "0900000000";
                    user.CCCD = "000000000000";
                    user.GioiTinh = "Nam";   
                    user.NgaySinh = DateTime.Now;

                    qldata.NGUOIDUNGs.Add(user);
                    try
                    {
                        qldata.SaveChanges();
                    }
                    catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                    {
                        string msg = "";
                        foreach (var validationErrors in dbEx.EntityValidationErrors)
                        {
                            foreach (var validationError in validationErrors.ValidationErrors)
                            {
                                msg += string.Format("Lỗi ở cột: {0} - Lý do: {1}\n",
                                    validationError.PropertyName, validationError.ErrorMessage);
                            }
                        }
                        throw new Exception("DỪNG LẠI ĐỌC LỖI: \n" + msg);
                    }
                }

                Session["nguoi"] = user;

                if (user.MaCV == "CV001" || user.MaCV == "CV002") return RedirectToAction("Index", "Admin");
                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                return RedirectToAction("DangNhap");
            }
        }

        //------------------------Sinh Ma Tu Dong--------------------
        private string SinhMaDP()
        {
            var lastDP = qldata.DATPHONGs
                               .OrderByDescending(x => x.MaDP)
                               .FirstOrDefault();

            if (lastDP == null)
            {
                return "DP001";
            }

            try
            {
                string phanSo = lastDP.MaDP.Substring(2);
                int soTiepTheo = int.Parse(phanSo) + 1;
                return "DP" + soTiepTheo.ToString("000");
            }
            catch
            {
                return "DP" + new Random().Next(100, 999).ToString();
            }
        }

        private string SinhMaHD()
        {
            var lastHD = qldata.HOADONs.OrderByDescending(x => x.MaHD).FirstOrDefault();
            if (lastHD == null) return "HD001";

            try
            {
                string phanSo = lastHD.MaHD.Substring(2);
                int nextNum = int.Parse(phanSo) + 1;
                if (nextNum > 999) return "HD" + new Random().Next(100, 999);
                return "HD" + nextNum.ToString("000");
            }
            catch
            {
                return "HD" + new Random().Next(100, 999).ToString();
            }
        }

        private string SinhMaCTHD()
        {
            var lastCT = qldata.CTHDs.OrderByDescending(x => x.MaCTHD).FirstOrDefault();
            if (lastCT == null) return "CT001";

            try
            {
                string phanSo = lastCT.MaCTHD.Substring(2);
                int nextNum = int.Parse(phanSo) + 1;
                if (nextNum > 999) return "CT" + new Random().Next(100, 999);
                return "CT" + nextNum.ToString("000");
            }
            catch
            {
                return "CT" + new Random().Next(100, 999).ToString();
            }
        }

    }
}