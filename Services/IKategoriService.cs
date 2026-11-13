using stok_takip.models;
namespace stok_takip.Services;

public interface IKategoriService
{
    List<Kategori> Listele();
    Kategori? Getir(int id);
    string? Ekle(Kategori yeniKategori);
    string? Sil(int id);
    string? Guncelle(int id, string yeniAd);
}