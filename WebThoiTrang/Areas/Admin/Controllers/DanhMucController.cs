using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    public class DanhMucController : AdminBaseController
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();

        // GET: Admin/DanhMuc
        public ActionResult Index(string tuKhoa)
        {
            var ds = db.DanhMucs.AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                ds = ds.Where(d => d.TenDanhMuc.Contains(tuKhoa));
            ViewBag.TuKhoa = tuKhoa;
            return View(ds.OrderBy(d => d.MaDanhMuc).ToList());
        }

        // GET: Admin/DanhMuc/Create
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TenDanhMuc,MoTa")] DanhMuc model)
        {
            if (db.DanhMucs.Any(d => d.TenDanhMuc == model.TenDanhMuc))
                ModelState.AddModelError("TenDanhMuc", "Tên danh mục đã tồn tại");
            if (!ModelState.IsValid) return View(model);

            model.TrangThai = true;
            db.DanhMucs.Add(model);
            db.SaveChanges();
            TempData["ThanhCong"] = "Đã thêm danh mục.";
            return RedirectToAction("Index");
        }

        // GET: Admin/DanhMuc/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var dm = db.DanhMucs.Find(id);
            if (dm == null) return HttpNotFound();
            return View(dm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(int id, [Bind(Include = "TenDanhMuc,MoTa")] DanhMuc model)
        {
            var dm = db.DanhMucs.Find(id);
            if (dm == null) return HttpNotFound();

            if (db.DanhMucs.Any(d => d.TenDanhMuc == model.TenDanhMuc && d.MaDanhMuc != id))
                ModelState.AddModelError("TenDanhMuc", "Tên danh mục đã tồn tại");
            if (!ModelState.IsValid)
            {
                model.MaDanhMuc = id;
                return View(model);
            }

            dm.TenDanhMuc = model.TenDanhMuc;
            dm.MoTa = model.MoTa;
            db.SaveChanges();
            TempData["ThanhCong"] = "Đã cập nhật danh mục.";
            return RedirectToAction("Index");
        }

        // Ẩn/hiện danh mục (xóa mềm), bắt buộc POST
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DoiTrangThai(int id)
        {
            var dm = db.DanhMucs.Find(id);
            if (dm == null) return HttpNotFound();
            dm.TrangThai = !dm.TrangThai;
            db.SaveChanges();
            TempData["ThanhCong"] = dm.TrangThai ? "Đã hiện danh mục." : "Đã ẩn danh mục.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
