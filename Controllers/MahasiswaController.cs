using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Data;

namespace SiakadKeuanganApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MahasiswaController : ControllerBase
{
    private readonly AppDbContext _context;

    public MahasiswaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var mahasiswas = await _context.Mahasiswas.OrderBy(m => m.Nama).ToListAsync();
        return Ok(new { success = true, count = mahasiswas.Count, data = mahasiswas });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var mahasiswa = await _context.Mahasiswas.FindAsync(id);
        if (mahasiswa == null)
            return NotFound(new { success = false, message = "Mahasiswa tidak ditemukan" });

        return Ok(new { success = true, data = mahasiswa });
    }
}