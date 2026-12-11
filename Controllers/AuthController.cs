using Microsoft.AspNetCore.Mvc;
using stok_takip.models;
using stok_takip.Services;

namespace stok_takip.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("kayit")]
    public IActionResult Kayit(GirisIstegi istek)
    {
        string? hata = _service.Kayit(istek);
        if (hata != null)
            return BadRequest(hata);

        return Ok("Kayıt oluşturuldu.");
    }

    [HttpPost("giris")]
    public IActionResult Giris(GirisIstegi istek)
    {
        var kullanici = _service.Giris(istek);
        if (kullanici == null)
            
            return Unauthorized("Kullanıcı adı veya şifre hatalı.");


        string token = _service.TokenUret(kullanici);
        return Ok(new { token = token, kullaniciAdi = kullanici.KullaniciAdi });
    }
}
