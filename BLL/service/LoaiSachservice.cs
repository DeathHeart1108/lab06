using System;
using System.Collections.Generic;
using DAL.entities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.service
{
    public class LoaiSachservice
    {
        public List<LoaiSach> GetAll()
        {
            Model1 context = new Model1();
            return context.LoaiSaches.ToList();
        }

        public LoaiSach FindById(int maLoai)
        {
            Model1 context = new Model1();
            return context.LoaiSaches.FirstOrDefault(p => p.MaLoai == maLoai);
        }

        public void Add(LoaiSach ls)
        {
            Model1 context = new Model1();
            context.LoaiSaches.Add(ls);
            context.SaveChanges();
        }

        public void Edit(LoaiSach ls)
        {
            Model1 context = new Model1();
            LoaiSach dbUpdate = context.LoaiSaches.FirstOrDefault(p => p.MaLoai == ls.MaLoai);
            if (dbUpdate != null)
            {
                dbUpdate.TenLoai = ls.TenLoai;
                context.SaveChanges();
            }
        }

        public void Delete(int maLoai)
        {
            Model1 context = new Model1();
            var existing = context.LoaiSaches.Find(maLoai);
            if (existing != null)
            {
                context.LoaiSaches.Remove(existing);
                context.SaveChanges();
            }
        }
    }
}
