using Microsoft.AspNetCore.Mvc;
using SiakadKeuanganApi.Services;

namespace SiakadKeuanganApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncController : ControllerBase
{
    private readonly SyncService _syncService;

    public SyncController(SyncService syncService)
    {
        _syncService = syncService;
    }

    [HttpPost("mahasiswa")]
    public async Task<IActionResult> SyncMahasiswa()
    {
        var result = await _syncService.SyncMahasiswaAsync();

        if (result.Success)
            return Ok(new { success = true, message = result.Message, data = new { result.TotalCount, result.AddedCount, result.UpdatedCount } });

        return StatusCode(500, new { success = false, message = result.Message });
    }
}