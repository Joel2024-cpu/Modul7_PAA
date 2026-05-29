using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SiakadKeuanganApi.Models;

[Table("riwayat_pembayaran")]
public class RiwayatPembayaran
{
    [Key]
    [Column("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("mahasiswa_id")]
    public string MahasiswaId { get; set; } = string.Empty;

    [Column("tagihan_id")]
    public string TagihanId { get; set; } = string.Empty;

    [Column("jumlah_dibayar")]
    public decimal JumlahDibayar { get; set; }

    [Column("tanggal_bayar")]
    public DateTime TanggalBayar { get; set; } = DateTime.UtcNow;

    [Column("metode_bayar")]
    public string MetodeBayar { get; set; } = string.Empty;

    [Column("bukti_bayar")]
    public string BuktiBayar { get; set; } = string.Empty;

    [ForeignKey("MahasiswaId")]
    public Mahasiswa? Mahasiswa { get; set; }

    [ForeignKey("TagihanId")]
    public Tagihan? Tagihan { get; set; }
}