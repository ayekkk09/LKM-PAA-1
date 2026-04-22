using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class KategoriController : ControllerBase
{
    private readonly DbContextApp _context;

    public KategoriController(DbContextApp context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _context.Kategori.ToListAsync();
        return Ok(new { status = "success", data });
    }


    [HttpPost]
    public async Task<IActionResult> Create(Kategori item)
    {
        if (string.IsNullOrEmpty(item.Nama))
            return BadRequest(new { status = "error", message = "Nama kategori wajib diisi" });

        item.Created_At = DateTime.UtcNow;
        item.Updated_At = DateTime.UtcNow;

        _context.Kategori.Add(item);
        await _context.SaveChangesAsync();

        return Ok(new { status = "success", message = "Berhasil tambah kategori" });
    }
}