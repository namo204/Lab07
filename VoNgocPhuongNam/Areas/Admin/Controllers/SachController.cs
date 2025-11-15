using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;
using System.IO;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class SachController : BaseAdminController
    {
        SachOnlineEntities db = new SachOnlineEntities();
        // GET: Admin/Sach
        public ActionResult Index(int ? page)
        {
            int iPageNum = (page ?? 1);
            int iPageSize = 7;

            return View(db.SACHes.ToList().OrderBy(n => n.MaSach).ToPagedList(iPageNum,iPageSize));
        }
        [HttpGet]
        public ActionResult Create() {
            // Lấy ds từ các table ChuDe, NhaXuatBan. Hiển thị Tên, khi chọn sẽ lấy Mã
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe");
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");
            return View();
        }

        public ActionResult Details(int id)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirm(int id, FormCollection f)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            // Kiểm tra xem sách có tồn tại trong bảng ChiTietDonHang không
            var ctdh = db.CHITIETDATHANGs.Where(ct => ct.MaSach == id);
            if (ctdh.Count() > 0)
            {
                // Nếu có, hiển thị thông báo
                ViewBag.ThongBao = "Sách này đang có trong bảng Chi tiết đặt hàng <br>" +
                                   "Nếu muốn xóa thì phải xóa hết mã sách này trong bảng Chi tiết đặt hàng";
                return View(sach);
            }

            // Xóa hết thông tin cuốn sách trong bảng VietSach trước khi xóa sách
            var vietsach = db.VIETSACHes.Where(vs => vs.MaSach == id).ToList();
            if (vietsach != null)
            {
                db.VIETSACHes.RemoveRange(vietsach);
            }

            db.SaveChanges();

            // Xóa sách
            db.SACHes.Remove(sach);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            // Hiển thị danh sách chủ đề và nhà xuất bản,
            // đồng thời chọn sẵn chủ đề và NXB hiện tại của cuốn sách
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe),
                                          "MaCD", "TenChuDe", sach.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB),
                                           "MaNXB", "TenNXB", sach.MaNXB);

            return View(sach);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(FormCollection f, HttpPostedFileBase FileUpload)
        {
            int maSach = int.Parse(f["iMaSach"]);
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == maSach);

            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe", sach.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB", sach.MaNXB);

            if (ModelState.IsValid)
            {
                // ✅ Nếu có upload ảnh mới thì thay đổi ảnh bìa
                if (FileUpload != null)
                {
                    // Lấy tên file
                    string sFileName = Path.GetFileName(FileUpload.FileName);

                    // Đường dẫn lưu file
                    string path = Path.Combine(Server.MapPath("~/Images"), sFileName);

                    // Kiểm tra xem file đã tồn tại chưa
                    if (!System.IO.File.Exists(path))
                    {
                        FileUpload.SaveAs(path);
                    }

                    sach.AnhBia = sFileName;
                }

                // ✅ Cập nhật dữ liệu sách
                sach.TenSach = f["sTenSach"];
                sach.MoTa = f["sMoTa"];
                sach.NgayCapNhat = Convert.ToDateTime(f["dNgayCapNhat"]);
                sach.SoLuongBan = int.Parse(f["iSoLuong"]);
                sach.GiaBan = decimal.Parse(f["mGiaBan"]);
                sach.MaCD = int.Parse(f["MaCD"]);
                sach.MaNXB = int.Parse(f["MaNXB"]);

                // ✅ Lưu vào CSDL
                db.SaveChanges();

                // Quay lại trang quản lý
                return RedirectToAction("Index");
            }

            // Nếu có lỗi validation
            return View(sach);
        }



    }
}