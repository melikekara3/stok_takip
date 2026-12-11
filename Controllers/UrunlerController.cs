using Microsoft.AspNetCore.Mvc;
using stok_takip.models;
using stok_takip.Services;
using Microsoft.AspNetCore.Authorization;

namespace stok_takip.Controllers;
//kurallar service de tanımlı controller sadece gelen istekleri service e yollayıp kontrol ettirip ona göre uyguluyor ya da hata gönderiyor
[Authorize]
[ApiController]
[Route("api/urunler")]
public class UrunlerController : ControllerBase
{
    private readonly IUrunService _service;

    public UrunlerController(IUrunService service)
    {
        _service = service;
    }

    [HttpGet]
    public List<Urun> Listele()
    {
        return _service.Listele();
    }

    [HttpGet("{id}")]
    public IActionResult Getir(int id)
    {
        var urun = _service.Getir(id);
        if (urun == null)
            return NotFound($"{id} numaralı ürün bulunamadı.");

        return Ok(urun);
    }

    [HttpPost]
    public IActionResult Ekle(Urun yeniUrun)
    {
        string? hata = _service.Ekle(yeniUrun);
        if (hata != null)
            return BadRequest(hata);

        return Ok(yeniUrun);
    }

    [HttpPut("{id}")]
    public IActionResult Guncelle(int id, Urun guncelBilgi)
    {
        if (_service.Getir(id) == null)
            return NotFound($"{id} numaralı ürün bulunamadı.");

        string? hata = _service.Guncelle(id, guncelBilgi);
        if (hata != null)
            return BadRequest(hata);

        return Ok(_service.Getir(id));
    }

    [HttpDelete("{id}")]
    public IActionResult Sil(int id)
    {
        bool silindi = _service.Sil(id);
        if (!silindi)
            return NotFound($"{id} numaralı ürün bulunamadı.");

        return Ok("Ürün silindi.");
    }
}