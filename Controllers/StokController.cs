using Microsoft.AspNetCore.Mvc;
using stok_takip.models;
using stok_takip.Services;
using Microsoft.AspNetCore.Authorization;

namespace stok_takip.Controllers;
[Authorize]
[ApiController]
[Route("api/stok")]
public class StokController : ControllerBase
{
    private readonly IStokService _service;

    public StokController(IStokService service)
    {
        _service = service;
    }
    
    [HttpGet("kritik")]
    public List<UrunStokDurumu> Kritik()
    {
        return _service.KritikUrunler();
    }
    
    [HttpGet("{urunId}")]
    public IActionResult Bakiye(int urunId)
    {
        int bakiye = _service.Bakiye(urunId);
        return Ok(new { urunId, bakiye });
    }

    
    [HttpGet("{urunId}/hareketler")]
    public List<StokHareketi> Hareketler(int urunId)
    {
        return _service.Hareketler(urunId);
    }

    
    [HttpPost("giris")]
    public IActionResult Giris(HareketIstegi istek)
    {
        string? hata = _service.GirisYap(istek);
        if (hata != null)
            return BadRequest(hata);

        return Ok($"Giriş kaydedildi. Yeni stok: {_service.Bakiye(istek.UrunId)}");
    }

    
    [HttpPost("cikis")]
    public IActionResult Cikis(HareketIstegi istek)
    {
        string? hata = _service.CikisYap(istek);
        if (hata != null)
            return BadRequest(hata);

        return Ok($"Çıkış kaydedildi. Yeni stok: {_service.Bakiye(istek.UrunId)}");
    }
}