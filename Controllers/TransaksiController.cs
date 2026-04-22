using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class TransaksiController : ControllerBase
{
    private readonly DbContextApp _context;

    public TransaksiController(DbContextApp context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _context.Transaksi
            .Include(t => t.Produk)
            .ThenInclude(p => p.Kategori)
            .ToListAsync();

        return Ok(new { status = "success", data });
    }


    [HttpPost]
    public async Task<IActionResult> Create(Transaksi item)
    {

        var produk = await _context.Produk.FindAsync(item.Product_Id);
        if (produk == null)
            return BadRequest(new { status = "error", message = "Produk tidak ditemukan" });

        item.Created_At = DateTime.UtcNow;
        item.Updated_At = DateTime.UtcNow;

        _context.Transaksi.Add(item);
        await _context.SaveChangesAsync();

        return Ok(new { status = "success", message = "Berhasil tambah transaksi" });
    }
}