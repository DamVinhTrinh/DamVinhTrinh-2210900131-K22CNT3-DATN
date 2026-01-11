using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLCoSoVatChat.Models;
using OfficeOpenXml;

namespace QLCoSoVatChat.Controllers
{
    public class TaiSanController : BaseController
    {
        private QLCoSoVatChatEntities db = new QLCoSoVatChatEntities();

        // 1. DANH SÁCH (Ai cũng được vào xem)
        public ActionResult Index(string searchString)
        {
            var taiSans = db.TaiSan.Include(t => t.LoaiTaiSan).Include(t => t.PhongBan);
            if (!String.IsNullOrEmpty(searchString))
            {
                taiSans = taiSans.Where(s => s.TenTaiSan.Contains(searchString));
            }
            return View(taiSans.ToList());
        }

        // 2. CHI TIẾT (Ai cũng được xem)
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            TaiSan taiSan = db.TaiSan.Find(id);
            if (taiSan == null) return HttpNotFound();
            return View(taiSan);
        }

        // 3. THÊM MỚI (Chỉ Admin-1 và Trưởng phòng-3)
        public ActionResult Create()
        {
            var user = Session["User"] as NguoiDung;
            if (user == null || (user.Quyen != 1 && user.Quyen != 3))
            {
                return RedirectToAction("Index", "Home"); // Chặn Nhân viên(0) và Kỹ thuật(2)
            }

            ViewBag.MaLoai = new SelectList(db.LoaiTaiSan, "MaLoai", "TenLoai");
            ViewBag.MaPhong = new SelectList(db.PhongBan, "MaPhong", "TenPhong");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaTaiSan,TenTaiSan,SoLuong,TinhTrang,NgayNhap,GhiChu,MaLoai,MaPhong")] TaiSan taiSan, HttpPostedFileBase fileUpload)
        {
            var user = Session["User"] as NguoiDung;
            if (user == null || (user.Quyen != 1 && user.Quyen != 3)) return RedirectToAction("Index", "Home");

            if (ModelState.IsValid)
            {
                if (fileUpload != null && fileUpload.ContentLength > 0)
                {
                    string fileName = Path.GetFileNameWithoutExtension(fileUpload.FileName);
                    string extension = Path.GetExtension(fileUpload.FileName);
                    fileName = fileName + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + extension;
                    taiSan.HinhAnh = "/Content/Images/" + fileName;
                    fileUpload.SaveAs(Server.MapPath("~/Content/Images/") + fileName);
                }
                db.TaiSan.Add(taiSan);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaLoai = new SelectList(db.LoaiTaiSan, "MaLoai", "TenLoai", taiSan.MaLoai);
            ViewBag.MaPhong = new SelectList(db.PhongBan, "MaPhong", "TenPhong", taiSan.MaPhong);
            return View(taiSan);
        }

        // 4. SỬA (Admin-1, Kỹ thuật-2, Trưởng phòng-3 được vào)
        public ActionResult Edit(int? id)
        {
            var user = Session["User"] as NguoiDung;
            // Chỉ chặn mỗi Nhân viên(0)
            if (user == null || (user.Quyen != 1 && user.Quyen != 2 && user.Quyen != 3))
            {
                return RedirectToAction("Index", "Home");
            }

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            TaiSan taiSan = db.TaiSan.Find(id);
            if (taiSan == null) return HttpNotFound();
            ViewBag.MaLoai = new SelectList(db.LoaiTaiSan, "MaLoai", "TenLoai", taiSan.MaLoai);
            ViewBag.MaPhong = new SelectList(db.PhongBan, "MaPhong", "TenPhong", taiSan.MaPhong);
            return View(taiSan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaTaiSan,TenTaiSan,SoLuong,TinhTrang,NgayNhap,GhiChu,MaLoai,MaPhong")] TaiSan taiSan, HttpPostedFileBase fileUpload)
        {
            var user = Session["User"] as NguoiDung;
            if (user == null || (user.Quyen != 1 && user.Quyen != 2 && user.Quyen != 3)) return RedirectToAction("Index", "Home");

            if (ModelState.IsValid)
            {
                if (fileUpload != null && fileUpload.ContentLength > 0)
                {
                    string fileName = Path.GetFileNameWithoutExtension(fileUpload.FileName);
                    string extension = Path.GetExtension(fileUpload.FileName);
                    fileName = fileName + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + extension;
                    taiSan.HinhAnh = "/Content/Images/" + fileName;
                    fileUpload.SaveAs(Server.MapPath("~/Content/Images/") + fileName);
                }
                else
                {
                    var oldItem = db.TaiSan.AsNoTracking().FirstOrDefault(x => x.MaTaiSan == taiSan.MaTaiSan);
                    if (oldItem != null) taiSan.HinhAnh = oldItem.HinhAnh;
                }
                db.Entry(taiSan).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaLoai = new SelectList(db.LoaiTaiSan, "MaLoai", "TenLoai", taiSan.MaLoai);
            ViewBag.MaPhong = new SelectList(db.PhongBan, "MaPhong", "TenPhong", taiSan.MaPhong);
            return View(taiSan);
        }

        // 5. XÓA (Chỉ Admin-1 và Trưởng phòng-3)
        public ActionResult Delete(int? id)
        {
            var user = Session["User"] as NguoiDung;
            if (user == null || (user.Quyen != 1 && user.Quyen != 3))
            {
                return RedirectToAction("Index", "Home"); // Chặn NV(0) và Kỹ thuật(2)
            }

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            TaiSan taiSan = db.TaiSan.Find(id);
            if (taiSan == null) return HttpNotFound();
            return View(taiSan);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var user = Session["User"] as NguoiDung;
            if (user == null || (user.Quyen != 1 && user.Quyen != 3)) return RedirectToAction("Index", "Home");

            TaiSan taiSan = db.TaiSan.Find(id);
            db.TaiSan.Remove(taiSan);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // 6. BÁO HỎNG (Ai cũng được báo)
        public ActionResult BaoHong(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            TaiSan taiSan = db.TaiSan.Find(id);
            if (taiSan == null) return HttpNotFound();
            return View(taiSan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanBaoHong(int id, string LyDoHuHong)
        {
            TaiSan taiSan = db.TaiSan.Find(id);
            if (taiSan != null)
            {
                // Cập nhật trạng thái
                taiSan.TinhTrang = "Yêu cầu sửa chữa - " + LyDoHuHong;
                db.Entry(taiSan).State = EntityState.Modified;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // 7. THỐNG KÊ & EXCEL
        public ActionResult ThongKe()
        {
            var data = db.TaiSan.ToList();
            ViewBag.SoLuongTot = data.Count(t => t.TinhTrang != null && (t.TinhTrang.Contains("Tốt") || t.TinhTrang.Contains("Mới")));
            ViewBag.SoLuongHong = data.Count(t => t.TinhTrang != null && (t.TinhTrang.Contains("Hỏng") || t.TinhTrang.Contains("Sửa") || t.TinhTrang.Contains("Yêu cầu")));
            ViewBag.SoLuongSua = data.Count(t => t.TinhTrang != null && t.TinhTrang.Contains("Sửa"));
            ViewBag.TongSo = data.Count;
            return View();
        }

        public ActionResult ExportToExcel()
        {
            var taiSans = db.TaiSan.Include(t => t.LoaiTaiSan).Include(t => t.PhongBan).ToList();
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DanhSachTaiSan");
                worksheet.Cells[1, 1].Value = "STT";
                worksheet.Cells[1, 2].Value = "Tên tài sản";
                worksheet.Cells[1, 3].Value = "Phòng ban";
                worksheet.Cells[1, 4].Value = "Tình trạng";

                int row = 2;
                for (int i = 0; i < taiSans.Count; i++)
                {
                    worksheet.Cells[row, 1].Value = i + 1;
                    worksheet.Cells[row, 2].Value = taiSans[i].TenTaiSan;
                    worksheet.Cells[row, 3].Value = taiSans[i].PhongBan?.TenPhong;
                    worksheet.Cells[row, 4].Value = taiSans[i].TinhTrang;
                    row++;
                }
                worksheet.Cells.AutoFitColumns();
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                string excelName = "BaoCao_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }

        protected override void Dispose(bool disposing) { if (disposing) db.Dispose(); base.Dispose(disposing); }

        // 8. DANH SÁCH SỰ CỐ (Dành riêng cho Admin xem các máy đang báo hỏng)
        // LƯU Ý: Hàm này bây giờ đã nằm TRONG Class rồi (Trước dấu ngoặc đóng class)
        public ActionResult BaoCaoSuCo()
        {
            var suCo = db.TaiSan.Where(x => x.TinhTrang.Contains("Hỏng")
                                         || x.TinhTrang.Contains("Sửa")
                                         || x.TinhTrang.Contains("Yêu cầu"))
                                .Include(t => t.PhongBan)
                                .ToList();
            return View(suCo);
        }

    } 
} 