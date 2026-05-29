using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KeuanganController : ControllerBase
{
    private readonly AppDbContext _context;

    public KeuanganController(AppDbContext context)
    {
        _context = context;
    }

    // ==================== UKT ====================

    [HttpGet("ukt/{mahasiswaId}")]
    public async Task<IActionResult> GetUkt(string mahasiswaId)
    {
        var ukt = await _context.Ukt.FirstOrDefaultAsync(u => u.MahasiswaId == mahasiswaId);
        if (ukt == null)
            return NotFound(new { success = false, message = "UKT tidak ditemukan" });
        return Ok(new { success = true, data = ukt });
    }

    [HttpPost("ukt")]
    public async Task<IActionResult> CreateUkt([FromBody] CreateUktRequest request)
    {
        var mahasiswa = await _context.Mahasiswas.FindAsync(request.MahasiswaId);
        if (mahasiswa == null)
            return BadRequest(new { success = false, message = "Mahasiswa tidak ditemukan" });

        var ukt = new Ukt
        {
            MahasiswaId = request.MahasiswaId,
            NominalUkt = request.NominalUkt,
            TahunAjaran = request.TahunAjaran
        };

        _context.Ukt.Add(ukt);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "UKT berhasil ditambahkan", data = ukt });
    }

    // ==================== TAGIHAN ====================

    [HttpGet("tagihan/mahasiswa/{mahasiswaId}")]
    public async Task<IActionResult> GetTagihanByMahasiswa(string mahasiswaId)
    {
        var tagihans = await _context.Tagihans
            .Where(t => t.MahasiswaId == mahasiswaId)
            .OrderByDescending(t => t.TanggalJatuhTempo)
            .ToListAsync();

        return Ok(new { success = true, count = tagihans.Count, data = tagihans });
    }

    [HttpPost("tagihan")]
    public async Task<IActionResult> CreateTagihan([FromBody] CreateTagihanRequest request)
    {
        var mahasiswa = await _context.Mahasiswas.FindAsync(request.MahasiswaId);
        if (mahasiswa == null)
            return BadRequest(new { success = false, message = "Mahasiswa tidak ditemukan" });

        var tagihan = new Tagihan
        {
            MahasiswaId = request.MahasiswaId,
            JenisTagihan = request.JenisTagihan,
            JumlahTagihan = request.JumlahTagihan,
            TanggalJatuhTempo = request.TanggalJatuhTempo.ToUniversalTime(),
            Status = "BELUM LUNAS",
            CreatedAt = DateTime.UtcNow
        };

        _context.Tagihans.Add(tagihan);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Tagihan berhasil dibuat", data = tagihan });
    }

    [HttpPut("tagihan/{id}/lunaskan")]
    public async Task<IActionResult> LunaskanTagihan(string id)
    {
        var tagihan = await _context.Tagihans.FindAsync(id);
        if (tagihan == null)
            return NotFound(new { success = false, message = "Tagihan tidak ditemukan" });

        if (tagihan.Status == "LUNAS")
            return BadRequest(new { success = false, message = "Tagihan sudah lunas" });

        tagihan.Status = "LUNAS";
        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Tagihan dilunaskan", data = tagihan });
    }

    // ==================== PEMBAYARAN ====================

    [HttpPost("pembayaran")]
    public async Task<IActionResult> BayarTagihan([FromBody] PembayaranRequest request)
    {
        var mahasiswa = await _context.Mahasiswas.FindAsync(request.MahasiswaId);
        if (mahasiswa == null)
            return BadRequest(new { success = false, message = "Mahasiswa tidak ditemukan" });

        var tagihan = await _context.Tagihans.FindAsync(request.TagihanId);
        if (tagihan == null)
            return BadRequest(new { success = false, message = "Tagihan tidak ditemukan" });

        if (tagihan.Status == "LUNAS")
            return BadRequest(new { success = false, message = "Tagihan sudah lunas" });

        if (request.JumlahDibayar < tagihan.JumlahTagihan)
            return BadRequest(new { success = false, message = $"Jumlah bayar kurang. Minimal: {tagihan.JumlahTagihan}" });

        var pembayaran = new RiwayatPembayaran
        {
            MahasiswaId = request.MahasiswaId,
            TagihanId = request.TagihanId,
            JumlahDibayar = request.JumlahDibayar,
            MetodeBayar = request.MetodeBayar,
            TanggalBayar = DateTime.UtcNow,
            BuktiBayar = request.BuktiBayar ?? ""
        };

        _context.RiwayatPembayarans.Add(pembayaran);
        tagihan.Status = "LUNAS";

        await _context.SaveChangesAsync();

        return Ok(new { success = true, message = "Pembayaran berhasil", data = pembayaran });
    }

    [HttpGet("pembayaran/mahasiswa/{mahasiswaId}")]
    public async Task<IActionResult> GetRiwayatPembayaran(string mahasiswaId)
    {
        var riwayat = await _context.RiwayatPembayarans
            .Where(r => r.MahasiswaId == mahasiswaId)
            .OrderByDescending(r => r.TanggalBayar)
            .ToListAsync();

        return Ok(new { success = true, count = riwayat.Count, data = riwayat });
    }
}