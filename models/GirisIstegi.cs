namespace stok_takip.models;

// Kayıt ve giriş sırasında kullanıcının gönderdiği bilgi.
// Veritabanı tablosu değil, sadece gelen isteğin şekli (HareketIstegi gibi).
public class GirisIstegi
{
    public string KullaniciAdi { get; set; } = "";
    public string Sifre { get; set; } = "";
}
