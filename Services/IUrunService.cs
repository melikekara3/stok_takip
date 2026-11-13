using stok_takip.models;
namespace stok_takip.Services;

public interface IUrunService
{
    List<Urun> Listele();
    Urun? Getir(int id);
    string? Ekle(Urun yeniUrun);
    string? Guncelle(int id, Urun guncelBilgi);
    bool Sil(int id);
}



