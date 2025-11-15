using System.Web.Mvc;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class BaseAdminController : Controller
    {
        // Hàm override để kiểm tra trước mỗi Action
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["Admin"] == null)
            {
                // Nếu chưa đăng nhập, chuyển hướng đến trang đăng nhập Admin
                filterContext.Result = new RedirectResult("~/Areas/Admin/Views/Home/Login");
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
