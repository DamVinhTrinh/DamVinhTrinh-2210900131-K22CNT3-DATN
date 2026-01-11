using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security; // Thư viện bảo mật
using QLCoSoVatChat.Models;

namespace QLCoSoVatChat.Controllers
{
    public class AccountController : Controller
    {
        private QLCoSoVatChatEntities db = new QLCoSoVatChatEntities();

        // GET: Trang đăng nhập
        public ActionResult Login()
        {
            return View();
        }

        // POST: Xử lý khi bấm nút Đăng nhập
        [HttpPost]
        public ActionResult Login(string taiKhoan, string matKhau)
        {
            // 1. Kiểm tra trong Database xem có tài khoản này không
            var user = db.NguoiDung.FirstOrDefault(u => u.TaiKhoan == taiKhoan && u.MatKhau == matKhau);

            if (user != null)
            {
                // 2. Nếu đúng -> Lưu trạng thái đăng nhập vào Session
                Session["User"] = user;

                // 3. Chuyển hướng về trang chủ
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // 4. Nếu sai -> Báo lỗi
                ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
                return View();
            }
        }

        // Chức năng Đăng xuất
        public ActionResult Logout()
        {
            Session.Clear(); // Xóa hết session
            return RedirectToAction("Login");
        }
    }
}