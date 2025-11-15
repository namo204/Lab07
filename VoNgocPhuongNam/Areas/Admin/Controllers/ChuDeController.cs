using System.Linq;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class ChuDeController : BaseAdminController
    {
        SachOnlineEntities db = new SachOnlineEntities();

        // 🟢 Danh sách chủ đề
        public ActionResult Index()
        {
            return View(db.CHUDEs.ToList().OrderBy(n => n.MaCD));
        }

        // 🟢 Thêm mới
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(CHUDE cd)
        {
            if (ModelState.IsValid)
            {
                db.CHUDEs.Add(cd);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cd);
        }

        // 🟡 Sửa
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var cd = db.CHUDEs.SingleOrDefault(n => n.MaCD == id);
            if (cd == null) return HttpNotFound();
            return View(cd);
        }

        [HttpPost]
        public ActionResult Edit(CHUDE cd)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cd).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cd);
        }

        // 🔴 Xóa
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var cd = db.CHUDEs.SingleOrDefault(n => n.MaCD == id);
            if (cd == null) return HttpNotFound();
            return View(cd);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var cd = db.CHUDEs.SingleOrDefault(n => n.MaCD == id);
            db.CHUDEs.Remove(cd);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
