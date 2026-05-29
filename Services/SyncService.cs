using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Services;

public class SyncService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SyncService> _logger;

    public SyncService(
        HttpClient httpClient,
        AppDbContext context,
        IConfiguration configuration,
        ILogger<SyncService> logger)
    {
        _httpClient = httpClient;
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<SyncResult> SyncMahasiswaAsync()
    {
        var result = new SyncResult();

        try
        {
            var apiUrl = _configuration["ApiSettings:MahasiswaApiUrl"];
            _logger.LogInformation("Mulai sinkronisasi dari {ApiUrl}", apiUrl);

            var response = await _httpClient.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
            {
                result.Success = false;
                result.Message = $"Gagal mengambil data. Status: {response.StatusCode}";
                return result;
            }

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var apiResponse = JsonSerializer.Deserialize<ApiResponseDto>(json, options);

            if (apiResponse?.Data == null || apiResponse.Data.Count == 0)
            {
                result.Success = false;
                result.Message = "Tidak ada data dari API";
                return result;
            }

            await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE riwayat_pembayaran CASCADE;");
            await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE tagihans CASCADE;");
            await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE ukt CASCADE;");
            await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE mahasiswas CASCADE;");

            foreach (var item in apiResponse.Data)
            {
                var mataKuliahJson = JsonSerializer.Serialize(item.MataKuliah ?? new List<string>());

                await _context.Database.ExecuteSqlRawAsync(
                    @"INSERT INTO mahasiswas (id, nama, prodi, status_akademik, mata_kuliah, created_at, updated_at) 
                      VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6})",
                    item.Id,
                    item.Nama,
                    item.Prodi,
                    item.StatusAkademik,
                    mataKuliahJson,
                    DateTime.UtcNow,
                    DateTime.UtcNow);
                result.AddedCount++;
            }

            result.Success = true;
            result.TotalCount = apiResponse.Data.Count;
            result.Message = $"Sinkronisasi selesai: {result.AddedCount} data ditambahkan";
            _logger.LogInformation(result.Message);
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Error: {ex.Message}";
            _logger.LogError(ex, result.Message);
        }

        return result;
    }
}

public class SyncResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int TotalCount { get; set; }
    public int AddedCount { get; set; }
    public int UpdatedCount { get; set; }
}