using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLCoSoVatChat.Models;

namespace QLCoSoVatChat.Controllers
{
    public class NguoiDungController : BaseController
    {
        private QLCoSoVatChatEntities db = new QLCoSoVatChatEntities();

        // 1. DANH SÁCH NGƯỜI DÙNG
        public ActionResult Index()
        {
            return View(db.NguoiDung.ToList());
        }

        // 2. TẠO TÀI KHOẢN MỚI
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TaiKhoan,MatKhau,HoTen,Quyen")] NguoiDung nguoiDung)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem tài khoản đã tồn tại chưa
                var check = db.NguoiDung.FirstOrDefault(s => s.TaiKhoan == nguoiDung.TaiKhoan);
                if (check == null)
                {
                    db.NguoiDung.Add(nguoiDung);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Tài khoản này đã tồn tại!";
                }
            }
            return View(nguoiDung);
        }

        // 3. XÓA TÀI KHOẢN
        public ActionResult Delete(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            NguoiDung nguoiDung = db.NguoiDung.Find(id);
            if (nguoiDung == null) return HttpNotFound();
            return View(nguoiDung);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            NguoiDung nguoiDung = db.NguoiDung.Find(id);
            // Không cho phép xóa chính mình (Admin đang đăng nhập)
            // (Đoạn này nâng cao, tạm thời cứ cho xóa hết)
            db.NguoiDung.Remove(nguoiDung);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}