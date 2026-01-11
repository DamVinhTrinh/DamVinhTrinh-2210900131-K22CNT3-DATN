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
    public class BaoTriController : Controller
    {
        private QLCoSoVatChatEntities db = new QLCoSoVatChatEntities();

        // GET: BaoTri
        public ActionResult Index()
        {
            // Lấy danh sách phiếu bảo trì
            return View(db.BaoTri.ToList());
        }

        // GET: BaoTri/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            BaoTri baoTri = db.BaoTri.Find(id);
            if (baoTri == null) return HttpNotFound();
            return View(baoTri);
        }

        // GET: BaoTri/Create
        // Nhận tham số maTaiSan từ nút Báo hỏng bên danh sách tài sản
        public ActionResult Create(int? maTaiSan)
        {
            // Nạp dữ liệu cho DropdownList
            ViewBag.MaTaiSan = new SelectList(db.TaiSan, "MaTaiSan", "TenTaiSan", maTaiSan);

            // Tạo model mặc định
            BaoTri model = new BaoTri();
            model.NgayBaoCao = DateTime.Now; // Ngày hiện tại
            model.TrangThai = 0; // 0: Mới báo cáo
            if (maTaiSan != null)
            {
                model.MaTaiSan = maTaiSan;
            }

            return View(model);
        }

        // POST: BaoTri/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaBaoTri,MaTaiSan,NgayBaoCao,NgayHoanThanh,ChiPhi,MoTaSuCo,TrangThai,NguoiThucHien")] BaoTri baoTri)
        {
            if (ModelState.IsValid)
            {
                // Tự động cập nhật tài sản thành "Đang bảo trì" khi mới tạo phiếu (nếu muốn)
                // Hoặc giữ nguyên logic cũ
                db.BaoTri.Add(baoTri);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Nếu lỗi nhập liệu, nạp lại Dropdown để tránh treo trang
            ViewBag.MaTaiSan = new SelectList(db.TaiSan, "MaTaiSan", "TenTaiSan", baoTri.MaTaiSan);
            return View(baoTri);
        }

        // GET: BaoTri/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            BaoTri baoTri = db.BaoTri.Find(id);
            if (baoTri == null) return HttpNotFound();

            // Nạp Dropdown cho form sửa
            ViewBag.MaTaiSan = new SelectList(db.TaiSan, "MaTaiSan", "TenTaiSan", baoTri.MaTaiSan);
            return View(baoTri);
        }

        // POST: BaoTri/Edit/5
        // --- ĐÂY LÀ HÀM QUAN TRỌNG NHẤT: XỬ LÝ LOGIC TỰ ĐỘNG CẬP NHẬT ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaBaoTri,MaTaiSan,NgayBaoCao,NgayHoanThanh,ChiPhi,MoTaSuCo,TrangThai,NguoiThucHien")] BaoTri baoTri)
        {
            if (ModelState.IsValid)
            {
                // 1. Cập nhật phiếu bảo trì
                db.Entry(baoTri).State = EntityState.Modified;

                // 2. LOGIC TỰ ĐỘNG: Nếu trạng thái là "Đã hoàn thành" (2) -> Sửa tài sản thành "Hoạt động tốt"
                if (baoTri.TrangThai == 2)
                {
                    var taiSan = db.TaiSan.Find(baoTri.MaTaiSan);
                    if (taiSan != null)
                    {
                        taiSan.TinhTrang = "Hoạt động tốt";
                        db.Entry(taiSan).State = EntityState.Modified;
                    }
                }

                // 3. (Tùy chọn) Nếu trạng thái là "Đang sửa" (1) -> Sửa tài sản thành "Đang sửa chữa"
                else if (baoTri.TrangThai == 1)
                {
                    var taiSan = db.TaiSan.Find(baoTri.MaTaiSan);
                    if (taiSan != null)
                    {
                        taiSan.TinhTrang = "Đang sửa chữa";
                        db.Entry(taiSan).State = EntityState.Modified;
                    }
                }

                // Lưu tất cả thay đổi vào Database
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            // Nạp lại Dropdown nếu lỗi form
            ViewBag.MaTaiSan = new SelectList(db.TaiSan, "MaTaiSan", "TenTaiSan", baoTri.MaTaiSan);
            return View(baoTri);
        }

        // GET: BaoTri/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            BaoTri baoTri = db.BaoTri.Find(id);
            if (baoTri == null) return HttpNotFound();
            return View(baoTri);
        }

        // POST: BaoTri/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            BaoTri baoTri = db.BaoTri.Find(id);
            db.BaoTri.Remove(baoTri);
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