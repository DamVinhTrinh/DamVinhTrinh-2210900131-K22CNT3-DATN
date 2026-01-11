using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLCoSoVatChat.Models;

namespace QLCoSoVatChat.Controllers
{
    public class ThongKeController : Controller
    {
        private QLCoSoVatChatEntities db = new QLCoSoVatChatEntities();

        // GET: ThongKe
        public ActionResult Index()
        {
            // 1. Tổng số lượng tài sản đang quản lý
            // (Dùng Sum để cộng dồn cột SoLuong)
            ViewBag.TongTaiSan = db.TaiSan.Sum(x => (int?)x.SoLuong) ?? 0;

            // 2. Số phiếu bảo trì đang chờ xử lý (TrangThai = 0)
            ViewBag.SuCoChoXuLy = db.BaoTri.Count(x => x.TrangThai == 0);

            // 3. Tổng chi phí bảo trì đã chi trả (Chỉ tính các phiếu đã xong: TrangThai = 2)
            ViewBag.TongChiPhi = db.BaoTri.Where(x => x.TrangThai == 2).Sum(x => (decimal?)x.ChiPhi) ?? 0;

            // 4. Số lượng tài sản theo tình trạng (Để vẽ biểu đồ tròn)
            // Lấy ra danh sách: { Tên tình trạng, Số lượng }
            var dataChart = db.TaiSan
                            .GroupBy(x => x.TinhTrang)
                            .Select(g => new {
                                Label = g.Key,
                                Value = g.Sum(x => (int?)x.SoLuong) ?? 0
                            })
                            .ToList();

            // Tách riêng mảng Tên và mảng Số liệu để gửi sang View
            ViewBag.ChartLabels = dataChart.Select(x => x.Label ?? "Chưa xác định").ToList();
            ViewBag.ChartValues = dataChart.Select(x => x.Value).ToList();

            return View();
        }
    }
}