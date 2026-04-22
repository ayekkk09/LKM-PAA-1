using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class ProdukController : ControllerBase
{
    private readonly DbContextApp _context;

    public ProdukController(DbContextApp context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _context.Produk
            .Include(p => p.Kategori)
            .ToListAsync();

        return Ok(new { status = "success", data });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _context.Produk
            .Include(p => p.Kategori)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (data == null)
            return NotFound(new { status = "error", message = "Data tidak ditemukan" });

        return Ok(new { status = "success", data });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Produk item)
    {
        var kategori = await _context.Kategori.FindAsync(item.Kategori_Id);
        if (kategori == null)
            return BadRequest(new { status = "error", message = "Kategori tidak ditemukan" });

        item.Created_At = DateTime.UtcNow;
        item.Updated_At = DateTime.UtcNow;

        _context.Produk.Add(item);
        await _context.SaveChangesAsync();

        return Ok(new { status = "success", message = "Berhasil tambah produk" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Produk item)
    {
        var data = await _context.Produk.FindAsync(id);

        if (data == null)
            return NotFound(new { status = "error", message = "Data tidak ditemukan" });

        data.Nama = item.Nama;
        data.Harga = item.Harga;
        data.Stok = item.Stok;
        data.Kategori_Id = item.Kategori_Id;
        data.Updated_At = DateTime.UtcNow;   

        await _context.SaveChangesAsync();

        return Ok(new { status = "success", message = "Berhasil update produk" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var data = await _context.Produk.FindAsync(id);

        if (data == null)
            return NotFound(new { status = "error", message = "Data tidak ditemukan" });

        _context.Produk.Remove(data);
        await _context.SaveChangesAsync();

        return Ok(new { status = "success", message = "Berhasil hapus produk" });
    }
}