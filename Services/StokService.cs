using stok_takip.Data;
using stok_takip.models;
namespace stok_takip.Services;

public class StokService : IStokService
{
    private readonly AppDbContext _db;

    public StokService(AppDbContext db)
    {
        _db = db;
    }

    public int Bakiye(int urunId)
    {
        int girisler = _db.StokHareketleri
            .Where(h => h.UrunId == urunId && h.Tip == HareketTipi.Giris)
            .Sum(h => h.Miktar);

        int cikislar = _db.StokHareketleri
            .Where(h => h.UrunId == urunId && h.Tip == HareketTipi.Cikis)
            .Sum(h => h.Miktar);

        return girisler - cikislar;
    }

    public List<StokHareketi> Hareketler(int urunId)
    {
        return _db.StokHareketleri
            .Where(h => h.UrunId == urunId)
            .OrderByDescending(h => h.Tarih)
            .ToList();
    }

    public string? GirisYap(HareketIstegi istek)
    {
        return HareketEkle(istek, HareketTipi.Giris);
    }

    public string? CikisYap(HareketIstegi istek)
    {
        return HareketEkle(istek, HareketTipi.Cikis);
    }

    private string? HareketEkle(HareketIstegi istek, HareketTipi tip)
    {
        if (istek.Miktar <= 0)
            return "Miktar sıfırdan büyük olmalı.";

        var urun = _db.Urunler.FirstOrDefault(u => u.Id == istek.UrunId);
        if (urun == null)
            return "Ürün bulunamadı.";

        if (tip == HareketTipi.Cikis)
        {
            int bakiye = Bakiye(istek.UrunId);
            if (istek.Miktar > bakiye)
                return $"Yetersiz stok. '{urun.Ad}' için mevcut: {bakiye}";
        }

        var hareket = new StokHareketi
        {
            UrunId = istek.UrunId,
            Tip = tip,
            Miktar = istek.Miktar,
            Tarih = DateTime.Now,
            Aciklama = istek.Aciklama
        };

        _db.StokHareketleri.Add(hareket);
        _db.SaveChanges();
        return null;
    }
    public List<UrunStokDurumu> KritikUrunler()
    {
        var sonuc = new List<UrunStokDurumu>();
        var urunler = _db.Urunler.ToList();

        foreach (var urun in urunler)
        {
            int bakiye = Bakiye(urun.Id);

            if (bakiye < urun.KritikSeviye)
            {
                sonuc.Add(new UrunStokDurumu
                {
                    UrunId = urun.Id,
                    Kod = urun.Kod,
                    Ad = urun.Ad,
                    Bakiye = bakiye,
                    KritikSeviye = urun.KritikSeviye
                });
            }
        }

        return sonuc;
    }
}