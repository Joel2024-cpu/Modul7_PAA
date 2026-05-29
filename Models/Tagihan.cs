using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SiakadKeuanganApi.Models;

[Table("tagihans")]
public class Tagihan
{
    [Key]
    [Column("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("mahasiswa_id")]
    public string MahasiswaId { get; set; } = string.Empty;

    [Column("jenis_tagihan")]
    public string JenisTagihan { get; set; } = string.Empty;

    [Column("jumlah_tagihan")]
    public decimal JumlahTagihan { get; set; }

    [Column("status")]
    public string Status { get; set; } = "BELUM LUNAS";

    [Column("tanggal_jatuh_tempo")]
    public DateTime TanggalJatuhTempo { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("MahasiswaId")]
    public Mahasiswa? Mahasiswa { get; set; }
}