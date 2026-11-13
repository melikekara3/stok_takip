using stok_takip.models;

namespace stok_takip.Services;

public interface IStokService
{
    int Bakiye(int urunId);
    List<StokHareketi> Hareketler(int urunId);
    string? GirisYap(HareketIstegi istek);
    string? CikisYap(HareketIstegi istek);
    List<UrunStokDurumu> KritikUrunler();
}