using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace StajVeIsTakipSistemi.DataAccess
{
    public class GenelRepository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenelRepository()
        {
            _context = new AppDbContext();
            _context.Database.EnsureCreated();
            _dbSet = _context.Set<T>();
        }

        public void Ekle(T varlik)
        {
            _dbSet.Add(varlik);
            _context.SaveChanges();
        }

        public void Guncelle(T varlik)
        {
            _dbSet.Update(varlik);
            _context.SaveChanges();
        }

        public void Sil(int id)
        {
            var silinecek = _dbSet.Find(id);
            if (silinecek != null)
            {
                _dbSet.Remove(silinecek);
                _context.SaveChanges();
            }
        }

        public T IdIleGetir(int id)
        {
            return _dbSet.Find(id);
        }

        public List<T> TumunuGetir()
        {
            return _dbSet.ToList();
        }
    }
}