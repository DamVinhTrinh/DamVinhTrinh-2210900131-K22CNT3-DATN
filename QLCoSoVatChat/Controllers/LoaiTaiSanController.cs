using QLCoSoVatChat.Models;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace QLCoSoVatChat.Controllers
{
    public class LoaiTaiSanController : BaseController
    {
        private QLCoSoVatChatEntities db = new QLCoSoVatChatEntities();

        // GET: LoaiTaiSan
        public ActionResult Index()
        {
            return View(db.LoaiTaiSan.ToList());
        }

        // GET: LoaiTaiSan/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiTaiSan loaiTaiSan = db.LoaiTaiSan.Find(id);
            if (loaiTaiSan == null)
            {
                return HttpNotFound();
            }
            return View(loaiTaiSan);
        }

        // GET: LoaiTaiSan/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: LoaiTaiSan/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaLoai,TenLoai")] LoaiTaiSan loaiTaiSan)
        {
            if (ModelState.IsValid)
            {
                db.LoaiTaiSan.Add(loaiTaiSan);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(loaiTaiSan);
        }

        // GET: LoaiTaiSan/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiTaiSan loaiTaiSan = db.LoaiTaiSan.Find(id);
            if (loaiTaiSan == null)
            {
                return HttpNotFound();
            }
            return View(loaiTaiSan);
        }

        // POST: LoaiTaiSan/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaLoai,TenLoai")] LoaiTaiSan loaiTaiSan)
        {
            if (ModelState.IsValid)
            {
                db.Entry(loaiTaiSan).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(loaiTaiSan);
        }

        // GET: LoaiTaiSan/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiTaiSan loaiTaiSan = db.LoaiTaiSan.Find(id);
            if (loaiTaiSan == null)
            {
                return HttpNotFound();
            }
            return View(loaiTaiSan);
        }

        // POST: LoaiTaiSan/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LoaiTaiSan loaiTaiSan = db.LoaiTaiSan.Find(id);
            db.LoaiTaiSan.Remove(loaiTaiSan);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
