using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLCoSoVatChat.Models; // Gọi Model để kết nối DB

namespace QLCoSoVatChat.Controllers
{
    public class HomeController : BaseController
    {
        private QLCoSoVatChatEntities db = new QLCoSoVatChatEntities();

        public ActionResult Index()
        {
            // 1. Đếm số lượng tài sản
            ViewBag.SoLuongTaiSan = db.TaiSan.Count();

            // 2. Đếm số tài sản đang hỏng/sửa
            ViewBag.SoLuongHong = db.TaiSan.Count(x => x.TinhTrang.Contains("Hỏng") || x.TinhTrang.Contains("Sửa"));

            // 3. Đếm số phòng ban
            ViewBag.SoLuongPhong = db.PhongBan.Count();

            // 4. Đếm số người dùng (MỚI THÊM)
            ViewBag.SoLuongNguoiDung = db.NguoiDung.Count();

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}