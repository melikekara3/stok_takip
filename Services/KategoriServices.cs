using stok_takip.Data;
using stok_takip.models;
namespace stok_takip.Services;

public class KategoriService : IKategoriService
{
    private readonly AppDbContext _db;

    public KategoriService(AppDbContext db)
    {
        _db = db;
    }

    public List<Kategori> Listele()
    {
        return _db.Kategoriler.OrderBy(k => k.Ad).ToList();
    }

    public Kategori? Getir(int id)
    {
        return _db.Kategoriler.FirstOrDefault(k => k.Id == id);
    }

    public string? Ekle(Kategori yeniKategori)
    {
        if (string.IsNullOrWhiteSpace(yeniKategori.Ad))
            return "Kategori adı boş olamaz.";

        bool adVarMi = _db.Kategoriler.Any(k => k.Ad == yeniKategori.Ad);
        if (adVarMi)
            return $"'{yeniKategori.Ad}' adında bir kategori zaten var.";

        yeniKategori.Id = 0;
        _db.Kategoriler.Add(yeniKategori);
        _db.SaveChanges();
        return null;
    }
    public string? Guncelle(int id, string yeniAd)
    {
        var kategori = _db.Kategoriler.FirstOrDefault(k => k.Id == id);
        if (kategori == null)
            return "Kategori bulunamadı.";

        if (string.IsNullOrWhiteSpace(yeniAd))
            return "Kategori adı boş olamaz.";

        bool adBaskasindaVar = _db.Kategoriler.Any(k => k.Ad == yeniAd && k.Id != id);
        if (adBaskasindaVar)
            return $"'{yeniAd}' adında bir kategori zaten var.";

        kategori.Ad = yeniAd;
        _db.SaveChanges();
        return null;
    }

    public string? Sil(int id)
    {
        var kategori = _db.Kategoriler.FirstOrDefault(k => k.Id == id);
        if (kategori == null)
            return "Kategori bulunamadı.";

        bool urunVarMi = _db.Urunler.Any(u => u.KategoriId == id);
        if (urunVarMi)
            return "Bu kategoride ürün var, silinemez.";

        _db.Kategoriler.Remove(kategori);
        _db.SaveChanges();
        return null;
    }
    
}