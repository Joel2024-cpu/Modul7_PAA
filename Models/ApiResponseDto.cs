using System.Text.Json.Serialization;

namespace SiakadKeuanganApi.Models;

public class ApiResponseDto
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("data")]
    public List<MahasiswaFromApi> Data { get; set; } = new();
}

public class MahasiswaFromApi
{
    [JsonPropertyName("_id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("nama")]
    public string Nama { get; set; } = string.Empty;

    [JsonPropertyName("programStudi")]
    public string Prodi { get; set; } = string.Empty;

    [JsonPropertyName("statusAkademik")]
    public string StatusAkademik { get; set; } = string.Empty;

    [JsonPropertyName("mataKuliah")]
    public List<string> MataKuliah { get; set; } = new();
}