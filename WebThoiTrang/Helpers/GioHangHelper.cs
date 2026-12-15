using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebThoiTrang.Controllers;
using WebThoiTrang.Models;

namespace WebThoiTrang.Helpers
{
    public static class GioHangHelper
    {
        private const string KeyGioHang = "GioHang";
        private const string KeyUserId = "GioHang_UserId";

        public static List<GioHangItem> NapTuDb(WebThoiTrangEntities db, HttpSessionStateBase session, int maNguoiDung)
        {
            var gioDb = db.GioHangs.FirstOrDefault(g => g.MaNguoiDung == maNguoiDung);
            var ds = new List<GioHangItem>();

            if (gioDb != null)
            {
                var chiTiets = db.ChiTietGioHangs
                    .Include(c => c.BienTheSanPham)
                    .Include(c => c.BienTheSanPham.SanPham)
                    .Where(c => c.MaGioHang == gioDb.MaGioHang && c.SoLuong > 0)
                    .OrderBy(c => c.MaChiTietGioHang)
                    .ToList();

                foreach (var ct in chiTiets)
                {
                    if (ct.BienTheSanPham == null) continue;
                    var bt = ct.BienTheSanPham;
                    var sp = bt.SanPham;

                    ds.Add(new GioHangItem
                    {
                        SoLuong = ct.SoLuong,
                        BienThe = new BienTheSanPham
                        {
                            MaBienThe = bt.MaBienThe,
                            MaSanPham = bt.MaSanPham,
                            MaSKU = bt.MaSKU,
                            KichCo = bt.KichCo,
                            MauSac = bt.MauSac,
                            GiaBan = bt.GiaBan,
                            SoLuongTon = bt.SoLuongTon,
                            TrangThai = bt.TrangThai,
                            SanPham = sp == null ? null : new SanPham
                            {
                                MaSanPham = sp.MaSanPham,
                                TenSanPham = sp.TenSanPham,
                                HinhAnhDaiDien = sp.HinhAnhDaiDien
                            }
                        }
                    });
                }
            }

            if (session != null)
            {
                session[KeyGioHang] = ds;
                session[KeyUserId] = maNguoiDung;
            }

            return ds;
        }

        public static List<GioHangItem> LayGioHangHienTai(WebThoiTrangEntities db, HttpSessionStateBase session)
        {
            if (!AuthHelper.DaDangNhap())
            {
                XoaSession(session);
                return new List<GioHangItem>();
            }

            int? maNguoiDung = AuthHelper.LayMaNguoiDung();
            if (!maNguoiDung.HasValue)
            {
                XoaSession(session);
                return new List<GioHangItem>();
            }

            return NapTuDb(db, session, maNguoiDung.Value);
        }

        public static void ThemVaoDb(WebThoiTrangEntities db, int maNguoiDung, int maBienThe, int soLuong)
        {
            if (soLuong < 1) soLuong = 1;

            var bt = db.BienTheSanPhams.FirstOrDefault(b => b.MaBienThe == maBienThe && b.TrangThai);
            if (bt == null) return;

            var now = DateTime.Now;
            var gioDb = db.GioHangs.FirstOrDefault(g => g.MaNguoiDung == maNguoiDung);
            if (gioDb == null)
            {
                gioDb = new GioHang
                {
                    MaNguoiDung = maNguoiDung,
                    NgayTao = now,
                    NgayCapNhat = now
                };
                db.GioHangs.Add(gioDb);
                db.SaveChanges();
            }

            var chiTiet = db.ChiTietGioHangs.FirstOrDefault(c => c.MaGioHang == gioDb.MaGioHang && c.MaBienThe == maBienThe);
            if (chiTiet == null)
            {
                db.ChiTietGioHangs.Add(new ChiTietGioHang
                {
                    MaGioHang = gioDb.MaGioHang,
                    MaBienThe = maBienThe,
                    SoLuong = soLuong
                });
            }
            else
            {
                chiTiet.SoLuong += soLuong;
            }

            gioDb.NgayCapNhat = now;
            db.SaveChanges();
        }

        public static void XoaKhoiDb(WebThoiTrangEntities db, int maNguoiDung, int maBienThe)
        {
            var gioDb = db.GioHangs.FirstOrDefault(g => g.MaNguoiDung == maNguoiDung);
            if (gioDb == null) return;

            var chiTiet = db.ChiTietGioHangs.FirstOrDefault(c => c.MaGioHang == gioDb.MaGioHang && c.MaBienThe == maBienThe);
            if (chiTiet != null)
            {
                db.ChiTietGioHangs.Remove(chiTiet);
                gioDb.NgayCapNhat = DateTime.Now;
                db.SaveChanges();
            }
        }

        public static void XoaTatCaTrongDb(WebThoiTrangEntities db, int maNguoiDung)
        {
            var gioDb = db.GioHangs.FirstOrDefault(g => g.MaNguoiDung == maNguoiDung);
            if (gioDb == null) return;

            var items = db.ChiTietGioHangs.Where(c => c.MaGioHang == gioDb.MaGioHang).ToList();
            if (items.Count > 0)
            {
                db.ChiTietGioHangs.RemoveRange(items);
                gioDb.NgayCapNhat = DateTime.Now;
                db.SaveChanges();
            }
        }

        public static void XoaSession(HttpSessionStateBase session)
        {
            if (session == null) return;
            session.Remove(KeyGioHang);
            session.Remove(KeyUserId);
        }

        public static int DemSoLuong(HttpSessionStateBase session)
        {
            if (!AuthHelper.DaDangNhap())
            {
                XoaSession(session);
                return 0;
            }

            int? maNguoiDung = AuthHelper.LayMaNguoiDung();
            if (!maNguoiDung.HasValue) return 0;

            var gio = session?[KeyGioHang] as List<GioHangItem>;
            var sessionUserId = session?[KeyUserId] as int?;

            if (gio == null || sessionUserId != maNguoiDung.Value)
            {
                using (var db = new WebThoiTrangEntities())
                {
                    gio = NapTuDb(db, session, maNguoiDung.Value);
                }
            }

            return gio.Sum(x => x.SoLuong);
        }
    }
}
