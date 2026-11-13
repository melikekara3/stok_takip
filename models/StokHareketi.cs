using stok_takip.models;

namespace stok_takip.models;

public enum HareketTipi
{
    Giris = 1,
    Cikis = 2
}

public class StokHareketi
{
    public int Id { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    public HareketTipi Tip { get; set; }
    public int Miktar { get; set; }
    public DateTime Tarih { get; set; }
    public string? Aciklama { get; set; }
}