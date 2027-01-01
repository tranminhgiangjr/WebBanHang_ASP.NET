using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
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
    }
}