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
    public class DieuChuyenController : Controller
    {
        private QLCoSoVatChatEntities db = new QLCoSoVatChatEntities();

        // 1. Xem lịch sử 
        public ActionResult Index(int? maTaiSan)
        {
            var list = db.LichSuDieuChuyen.AsQueryable();

            if (maTaiSan != null)
            {
                list = list.Where(x => x.MaTaiSan == maTaiSan);
                var ts = db.TaiSan.Find(maTaiSan);
                if (ts != null) ViewBag.TenTaiSan = ts.TenTaiSan;
            }

            // Sửa tên cột sắp xếp thành NgayChuyen
            return View(list.OrderByDescending(x => x.NgayChuyen).ToList());
        }

        // 2. Giao diện "Chuyển phòng"
        public ActionResult Create(int? maTaiSan)
        {
            if (maTaiSan == null) return RedirectToAction("Index", "TaiSan");

            var taiSan = db.TaiSan.Find(maTaiSan);
            if (taiSan == null) return HttpNotFound();

            LichSuDieuChuyen model = new LichSuDieuChuyen();
            model.MaTaiSan = maTaiSan;
            // Sửa thành NgayChuyen
            model.NgayChuyen = DateTime.Now;

            ViewBag.TenTaiSan = taiSan.TenTaiSan;
            ViewBag.PhongHienTai = taiSan.PhongBan != null ? taiSan.PhongBan.TenPhong : "Chưa có phòng";

            // Dropdown chọn phòng MỚI -> Gán vào DenPhong
            ViewBag.DenPhong = new SelectList(db.PhongBan.Where(p => p.MaPhong != taiSan.MaPhong), "MaPhong", "TenPhong");

            return View(model);
        }

        // 3. Xử lý Logic chuyển phòng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LichSuDieuChuyen lichSu)
        {
            if (ModelState.IsValid)
            {
                // A. Lưu lịch sử
                db.LichSuDieuChuyen.Add(lichSu);

                // B. Cập nhật vị trí mới cho Tài sản (Dùng cột DenPhong)
                var taiSan = db.TaiSan.Find(lichSu.MaTaiSan);
                if (taiSan != null && lichSu.DenPhong != null)
                {
                    taiSan.MaPhong = lichSu.DenPhong;
                    db.Entry(taiSan).State = EntityState.Modified;
                }

                db.SaveChanges();

                return RedirectToAction("Index", "TaiSan");
            }

            ViewBag.DenPhong = new SelectList(db.PhongBan, "MaPhong", "TenPhong", lichSu.DenPhong);
            return View(lichSu);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}