using stok_takip.Data;
using stok_takip.models;
using Microsoft.EntityFrameworkCore;

namespace stok_takip.Services;

public class UrunService : IUrunService
{
    private readonly AppDbContext _db;

    public UrunService(AppDbContext db) //vertiabanı bağlantısı
    {
        _db = db;
    }

    public List<Urun> Listele()
    {
        return _db.Urunler.Include(u => u.Kategori).ToList();//include demezsek EF sadece urunler tablosunu okur
    }

    public Urun? Getir(int id)
    {
        return _db.Urunler.Include(u => u.Kategori).FirstOrDefault(u => u.Id == id);
    }

    public string? Ekle(Urun yeniUrun)
    {
        string? hata = KontrolEt(yeniUrun, 0); //string? = ya hata döner ya da null
        if (hata != null)
            return hata;    // burda yeni ürün ıd sine 0 veriyoruz çünkü veritabanında 0 dan başlayan veri olmaz 1 den başlar bu sayede kontrolet ten geçer . sonrasında da ıd yi 0 yapıp savechanges e gönderiyoruz savechanges otomatik olarak sıradaki ıd yi veriyor ürüne

        yeniUrun.Id = 0;
        yeniUrun.Kategori = null; //kategoriyi sadece id olarak alabiliriz string girilemez 
        _db.Urunler.Add(yeniUrun);
        _db.SaveChanges();
        return null;
    }

    public string? Guncelle(int id, Urun guncelBilgi)
    {
        var urun = _db.Urunler.FirstOrDefault(u => u.Id == id);
        if (urun == null)
            return "Ürün bulunamadı.";

        string? hata = KontrolEt(guncelBilgi, id);
        if (hata != null)
            return hata;

        urun.Kod = guncelBilgi.Kod;
        urun.Ad = guncelBilgi.Ad;
        urun.Fiyat = guncelBilgi.Fiyat;
        urun.KategoriId = guncelBilgi.KategoriId;
        urun.KritikSeviye = guncelBilgi.KritikSeviye;
        _db.SaveChanges();
        return null;
    }

    public bool Sil(int id)
    {
        var urun = _db.Urunler.FirstOrDefault(u => u.Id == id);
        if (urun == null)
            return false;

        _db.Urunler.Remove(urun);
        _db.SaveChanges();
        return true;
    }

    
    private string? KontrolEt(Urun urun, int kendiId) 
    {
        if (string.IsNullOrWhiteSpace(urun.Kod))
            return "Ürün kodu boş olamaz.";

        if (string.IsNullOrWhiteSpace(urun.Ad))
            return "Ürün adı boş olamaz.";

        if (urun.Fiyat < 0)
            return "Fiyat eksi olamaz.";

        bool kodBaskasindaVar = _db.Urunler.Any(u => u.Kod == urun.Kod && u.Id != kendiId);
        if (kodBaskasindaVar)
            return $"'{urun.Kod}' kodu başka bir ürüne ait.";

        bool kategoriVar = _db.Kategoriler.Any(k => k.Id == urun.KategoriId);
        if (!kategoriVar)
            return "Geçerli bir kategori seçin.";

        return null;
    }
}