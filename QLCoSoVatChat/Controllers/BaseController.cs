using System.Web.Mvc;
using System.Web.Routing;
using QLCoSoVatChat.Models; // Đổi namespace nếu cần

namespace QLCoSoVatChat.Controllers
{
    // Kế thừa từ Controller gốc
    public class BaseController : Controller
    {
        // Hàm này tự động chạy trước khi vào bất kỳ trang nào
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Kiểm tra: Nếu Session trống (chưa đăng nhập)
            if (Session["User"] == null)
            {
                // Đá ngay về trang Login
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Account", action = "Login" })
                );
            }

            base.OnActionExecuting(filterContext);
        }
    }
}