using Microsoft.AspNetCore.Identity;
using stok_takip.Data;
using stok_takip.models;

namespace stok_takip.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    private readonly PasswordHasher<Kullanici> _hasher = new();
    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }
    public string? Kayit(GirisIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.KullaniciAdi))
            return "Kullanıcı adı boş olamaz.";

        if (string.IsNullOrWhiteSpace(istek.Sifre) || istek.Sifre.Length < 6)
            return "Şifre en az 6 karakter olmalı.";

        bool adVarMi = _db.Kullanicilar.Any(k => k.KullaniciAdi == istek.KullaniciAdi);
        if (adVarMi)
            return $"'{istek.KullaniciAdi}' kullanıcı adı zaten alınmış.";

        var kullanici = new Kullanici
        {
            KullaniciAdi = istek.KullaniciAdi,
            Rol = "Calisan"
        };

        kullanici.SifreHash = _hasher.HashPassword(kullanici, istek.Sifre);

        _db.Kullanicilar.Add(kullanici);
        _db.SaveChanges();
        return null;
    }

    public Kullanici? Giris(GirisIstegi istek)
    {
        var kullanici = _db.Kullanicilar.FirstOrDefault(k => k.KullaniciAdi == istek.KullaniciAdi);
        if (kullanici == null)
            return null;

        // Girilen şifreyi hash'leyip kayıtlı hash ile karşılaştırır
        var sonuc = _hasher.VerifyHashedPassword(kullanici, kullanici.SifreHash, istek.Sifre);
        if (sonuc == PasswordVerificationResult.Failed)
            return null;

        return kullanici;
    }
    public string TokenUret(Kullanici kullanici)
    {
        var bilgiler = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
        new Claim(ClaimTypes.Name, kullanici.KullaniciAdi)
    };

        var anahtar = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Anahtar"]!));
        var muhur = new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Yayinci"],
            audience: _config["Jwt:Yayinci"],
            claims: bilgiler,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:SureDakika"]!)),
            signingCredentials: muhur);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
