using System.Linq;
using System.Web.Mvc;
using WebThoiTrang.Areas.Admin.Models;
using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    public class BienTheController : AdminBaseController
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();

        public ActionResult Index(int? maSanPham)
        {
            if (maSanPham == null) return new HttpStatusCodeResult(400);
            var sp = db.SanPhams.Find(maSanPham);
            if (sp == null) return HttpNotFound();

            int ma = maSanPham.Value;
            var items = db.BienTheSanPhams
                .Where(b => b.MaSanPham == ma)
                .OrderBy(b => b.MaBienThe)
                .Select(b => new BienTheItemVM
                {
                    MaBienThe = b.MaBienThe,
                    MaSKU = b.MaSKU,
                    KichCo = b.KichCo,
                    MauSac = b.MauSac,
                    GiaBan = b.GiaBan,
                    SoLuongTon = b.SoLuongTon,
                    TrangThai = b.TrangThai
                }).ToList();

            return View(new BienTheListVM { MaSanPham = ma, TenSanPham = sp.TenSanPham, Items = items });
        }

        public ActionResult Create(int? maSanPham)
        {
            if (maSanPham == null) return new HttpStatusCodeResult(400);
            var sp = db.SanPhams.Find(maSanPham);
            if (sp == null) return HttpNotFound();

            return View(TaoForm(new BienTheFormVM
            {
                MaSanPham = sp.MaSanPham,
                TenSanPham = sp.TenSanPham,
                TrangThai = true,
                SoLuongTon = 0
            }));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(BienTheFormVM vm)
        {
            var sp = db.SanPhams.Find(vm.MaSanPham);
            if (sp == null) return HttpNotFound();

            vm.TenSanPham = sp.TenSanPham;
            KiemTraTrung(vm);
            if (!ModelState.IsValid) return View(TaoForm(vm));

            db.BienTheSanPhams.Add(new BienTheSanPham
            {
                MaSanPham = vm.MaSanPham,
                MaSKU = vm.MaSKU.Trim(),
                KichCo = vm.KichCo.Trim(),
                MauSac = vm.MauSac.Trim(),
                GiaBan = vm.GiaBan.Value,
                SoLuongTon = vm.SoLuongTon.Value,
                TrangThai = vm.TrangThai
            });
            db.SaveChanges();
            TempData["ThanhCong"] = "Đã thêm biến thể.";
            return RedirectToAction("Index", new { maSanPham = vm.MaSanPham });
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(400);
            var bt = db.BienTheSanPhams.Find(id);
            if (bt == null) return HttpNotFound();

            return View(TaoForm(new BienTheFormVM
            {
                MaBienThe = bt.MaBienThe,
                MaSanPham = bt.MaSanPham,
                TenSanPham = bt.SanPham.TenSanPham,
                MaSKU = bt.MaSKU,
                KichCo = bt.KichCo,
                MauSac = bt.MauSac,
                GiaBan = bt.GiaBan,
                SoLuongTon = bt.SoLuongTon,
                TrangThai = bt.TrangThai
            }));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(BienTheFormVM vm)
        {
            var bt = db.BienTheSanPhams.Find(vm.MaBienThe);
            if (bt == null) return HttpNotFound();

            vm.MaSanPham = bt.MaSanPham;               // không tin giá trị gửi từ form
            vm.TenSanPham = bt.SanPham.TenSanPham;
            KiemTraTrung(vm);
            if (!ModelState.IsValid) return View(TaoForm(vm));

            bt.MaSKU = vm.MaSKU.Trim();
            bt.KichCo = vm.KichCo.Trim();
            bt.MauSac = vm.MauSac.Trim();
            bt.GiaBan = vm.GiaBan.Value;
            bt.SoLuongTon = vm.SoLuongTon.Value;
            bt.TrangThai = vm.TrangThai;
            db.SaveChanges();
            TempData["ThanhCong"] = "Đã cập nhật biến thể.";
            return RedirectToAction("Index", new { maSanPham = bt.MaSanPham });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DoiTrangThai(int id)
        {
            var bt = db.BienTheSanPhams.Find(id);
            if (bt == null) return HttpNotFound();
            bt.TrangThai = !bt.TrangThai;
            db.SaveChanges();
            TempData["ThanhCong"] = bt.TrangThai ? "Đã mở bán biến thể." : "Đã ẩn biến thể.";
            return RedirectToAction("Index", new { maSanPham = bt.MaSanPham });
        }

        private void KiemTraTrung(BienTheFormVM vm)
        {
            if (string.IsNullOrWhiteSpace(vm.MaSKU) || string.IsNullOrWhiteSpace(vm.KichCo) || string.IsNullOrWhiteSpace(vm.MauSac))
                return;
            string sku = vm.MaSKU.Trim(), size = vm.KichCo.Trim(), mau = vm.MauSac.Trim();

            if (db.BienTheSanPhams.Any(b => b.MaSKU == sku && b.MaBienThe != vm.MaBienThe))
                ModelState.AddModelError("MaSKU", "Mã SKU đã tồn tại");
            if (db.BienTheSanPhams.Any(b => b.MaSanPham == vm.MaSanPham && b.KichCo == size && b.MauSac == mau && b.MaBienThe != vm.MaBienThe))
                ModelState.AddModelError("", "Sản phẩm đã có biến thể cùng kích cỡ và màu sắc này");
        }

        private BienTheFormVM TaoForm(BienTheFormVM vm)
        {
            vm.KichCos = LuaChonBienThe.Tao(LuaChonBienThe.KichCo, vm.KichCo);
            vm.MauSacs = LuaChonBienThe.Tao(LuaChonBienThe.MauSac, vm.MauSac);
            return vm;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}