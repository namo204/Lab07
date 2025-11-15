using System.Linq;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class HomeController : Controller // ❌ Bỏ kế thừa BaseAdminController
    {
        SachOnlineEntities db = new SachOnlineEntities();

        // 🏠 Trang chính của Admin (sau khi đăng nhập)
        public ActionResult Index()
        {
            if (Session["Admin"] == null)
                return RedirectToAction("Login", "Home");

            return View();
        }

        // 🔐 GET: /Admin/Home/Login
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // 🔐 POST: /Admin/Home/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(FormCollection f)
        {
            string sTenDN = f["UserName"];
            string sMatKhau = f["Password"];

            ADMIN ad = db.ADMINs.SingleOrDefault(n => n.TenDN == sTenDN && n.MatKhau == sMatKhau);
            if (ad != null)
            {
                Session["Admin"] = ad;
                return RedirectToAction("Index", "Home"); // ✅ Đăng nhập xong vào trang chính
            }

            ViewBag.ThongBao = "❌ Tên đăng nhập hoặc mật khẩu không đúng";
            return View();
        }

        // 🚪 Đăng xuất
        public ActionResult LoginLogout()
        {
            Session["Admin"] = null;
            return RedirectToAction("LoginLogout", "Home");
        }
    }
}
