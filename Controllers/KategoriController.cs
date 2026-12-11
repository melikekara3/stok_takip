using Microsoft.AspNetCore.Mvc;
using stok_takip.models;
using stok_takip.Services;
using Microsoft.AspNetCore.Authorization;

namespace stok_takip.Controllers;
[Authorize]
[ApiController]
[Route("api/kategoriler")]
public class KategorilerController : ControllerBase
{
    private readonly IKategoriService _service;

    public KategorilerController(IKategoriService service)
    {
        _service = service;
    }

    [HttpGet]
    public List<Kategori> Listele()
    {
        return _service.Listele();
    }

    [HttpPost]
    public IActionResult Ekle(Kategori yeniKategori)
    {
        string? hata = _service.Ekle(yeniKategori);
        if (hata != null)
            return BadRequest(hata);

        return Ok(yeniKategori);
    }
    [HttpPut("{id}")]
    public IActionResult Guncelle(int id, Kategori guncelBilgi)
    {
        if (_service.Getir(id) == null)
            return NotFound($"{id} numaralı kategori bulunamadı.");

        string? hata = _service.Guncelle(id, guncelBilgi.Ad);
        if (hata != null)
            return BadRequest(hata);

        return Ok(_service.Getir(id));
    }

    [HttpDelete("{id}")]
    public IActionResult Sil(int id)
    {
        if (_service.Getir(id) == null)
            return NotFound($"{id} numaralı kategori bulunamadı.");

        string? hata = _service.Sil(id);
        if (hata != null)
            return BadRequest(hata);

        return Ok("Kategori silindi.");

    }

   
    
}