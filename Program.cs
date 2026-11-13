using Microsoft.EntityFrameworkCore;
using stok_takip.Data;
using stok_takip.models;
using System;
using stok_takip.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Varsayilan")));
builder.Services.AddScoped<IUrunService, UrunService>();
builder.Services.AddScoped<IKategoriService, KategoriService>();
builder.Services.AddScoped<IStokService, StokService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.Migrate();

    if (!db.Kategoriler.Any())
    {
        var kirtasiye = new Kategori { Ad = "Kýrtasiye" };
        var gida = new Kategori { Ad = "Gýda" };

        db.Urunler.Add(new Urun { Kod = "U001", Ad = "Kalem", Fiyat = 10, Kategori = kirtasiye });
        db.Urunler.Add(new Urun { Kod = "U002", Ad = "Defter", Fiyat = 45, Kategori = kirtasiye });
        db.Urunler.Add(new Urun { Kod = "U003", Ad = "Su", Fiyat = 5, Kategori = gida });
        db.SaveChanges();
    }
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// wwwroot klasöründeki arayüz sayfasýný (index.html) sunar
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
