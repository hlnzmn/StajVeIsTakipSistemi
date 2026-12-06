using System.Collections.Generic;

namespace StajVeIsTakipSistemi.DataAccess
{
    public interface IRepository<T> where T : class
    {
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
        List<T> TumunuGetir();
    }
}