using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace SiakadKeuanganApi.Models;

[Table("mahasiswas")]
public class Mahasiswa
{
    [Key]
    [Column("id")]
    public string Id { get; set; } = string.Empty;

    [Column("nama")]
    public string Nama { get; set; } = string.Empty;

    [Column("prodi")]
    public string Prodi { get; set; } = string.Empty;

    [Column("status_akademik")]
    public string StatusAkademik { get; set; } = string.Empty;

    [Column("mata_kuliah")]
    public string MataKuliahJson { get; set; } = "[]";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public List<string> MataKuliah
    {
        get => string.IsNullOrEmpty(MataKuliahJson) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(MataKuliahJson) ?? new List<string>();
        set => MataKuliahJson = JsonSerializer.Serialize(value ?? new List<string>());
    }
}