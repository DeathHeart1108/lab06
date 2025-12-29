using System;
using System.Collections.Generic;
using System.Linq;
using DAL.entities;

namespace BLL.service
{
    public class Sachservice
    {
        // Lấy tất cả sách, bao gồm LoaiSach và HinhAnhByte
        public List<Sach> GetAll()
        {
            using (Model1 context = new Model1())
            {
                return context.Saches.Include("LoaiSach").ToList();
            }
        }

        // Tìm kiếm sách theo keyword
        public List<Sach> Search(string keyword)
        {
            using (Model1 context = new Model1())
            {
                return context.Saches.Include("LoaiSach")
                            .Where(s => s.MaSach.Contains(keyword) ||
                                        s.TenSach.Contains(keyword) ||
                                        s.NamXB.ToString().Contains(keyword))
                            .ToList();
            }
        }

        // Tìm sách theo MaSach
        public Sach FindById(string maSach)
        {
            using (Model1 context = new Model1())
            {
                return context.Saches.Include("LoaiSach")
                            .FirstOrDefault(s => s.MaSach == maSach);
            }
        }

        // Thêm sách mới, bao gồm ảnh
        public void Add(Sach s)
        {
            using (Model1 context = new Model1())
            {
                context.Saches.Add(s); // s.HinhAnhByte đã có từ Form
                context.SaveChanges();
            }
        }

        // Cập nhật sách, bao gồm ảnh
        public void Update(Sach s)
        {
            using (Model1 context = new Model1())
            {
                var existing = context.Saches.Find(s.MaSach);
                if (existing != null)
                {
                    existing.TenSach = s.TenSach;
                    existing.NamXB = s.NamXB;
                    existing.MaLoai = s.MaLoai;

                    // Cập nhật ảnh nếu có
                    if (s.HinhAnh != null)
                        existing.HinhAnh = s.HinhAnh;

                    context.SaveChanges();
                }
            }
        }

        // Xóa sách
        public void Delete(string maSach)
        {
            using (Model1 context = new Model1())
            {
                var existing = context.Saches.Find(maSach);
                if (existing != null)
                {
                    context.Saches.Remove(existing);
                    context.SaveChanges();
                }
            }
        }

        // Dữ liệu báo cáo
        public List<ReportDTO> GetReportData()
        {
            using (Model1 context = new Model1())
            {
                var list = context.Saches.Include("LoaiSach")
                    .Select(s => new ReportDTO
                    {
                        MaSach = s.MaSach,
                        TenSach = s.TenSach,
                        NamXB = s.NamXB,
                        TenLoai = s.LoaiSach != null ? s.LoaiSach.TenLoai : ""
                    })
                    .OrderByDescending(x => x.NamXB)
                    .ToList();
                return list;
            }
        }
    }
}
