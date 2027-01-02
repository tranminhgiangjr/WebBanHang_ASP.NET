using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using WebBanHang.Models;

namespace WebBanHang.Controllers
{
    public class SanPhamController : Controller
    {
        // GET: SanPham
        public ActionResult Index(string tenSanPham,string moTa,double? gia)
        {
            ViewBag.tenSanPham = tenSanPham;
            ViewBag.moTa = moTa;
            ViewBag.gia = gia;
            QuanLyBanHangEntities db = new QuanLyBanHangEntities();
            var danhSach = db.SanPhams.ToList();
            var kqTimKiem = db.SanPhams.Where(item => 
            (string.IsNullOrEmpty(tenSanPham) || item.TenSanPham.ToLower().Contains(tenSanPham.ToLower()) == true)
            && (string.IsNullOrEmpty(moTa) || item.MoTa.ToLower().Contains(moTa.ToLower()) == true)
            && (gia == null || item.DonGia == gia)
            ).ToList();
            return View(kqTimKiem);
        }
        public ActionResult ThemMoi()
        {
            SanPham sanPhamMoi = new SanPham();
            sanPhamMoi.DonGia = 0;
            sanPhamMoi.ThoiGianTao = DateTime.Now;
            sanPhamMoi.PhanLoai = "Loại 1";
            sanPhamMoi.HetHang = true;
            return View(sanPhamMoi);
        }
        [HttpPost]
        public ActionResult ThemMoi(SanPham sanPhamMoi) { 
            //Check dữ liệu bắt buộc
            if(string.IsNullOrEmpty(sanPhamMoi.TenSanPham) == true)
            {
                ModelState.AddModelError("TenSanPham","Thiếu tên sản phẩm");
                return View();
            }
            //SanPham sp = new SanPham();
            //sp.TenSanPham = model.TenSanPham;
            //sp.MoTa = model.MoTa;
            //sp.DonGia = model.DonGia;
            QuanLyBanHangEntities db = new QuanLyBanHangEntities();
            db.SanPhams.Add(sanPhamMoi);
            db.SaveChanges();
            //Cách chuyển hướng:
            //Chuyển về View cùng Controller
            return RedirectToAction("Index");
            //Return về 1 link cụ thể
        }
    }
}