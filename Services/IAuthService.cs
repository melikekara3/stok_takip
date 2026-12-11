using stok_takip.models;

namespace stok_takip.Services;

public interface IAuthService
{
   
    string? Kayit(GirisIstegi istek);
    Kullanici? Giris(GirisIstegi istek);
    string TokenUret(Kullanici kullanici);
}
