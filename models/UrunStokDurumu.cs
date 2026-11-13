namespace stok_takip.models;

public class UrunStokDurumu
{
    public int UrunId { get; set; }
    public string Kod { get; set; } = "";
    public string Ad { get; set; } = "";
    public int Bakiye { get; set; }
    public int KritikSeviye { get; set; }
}