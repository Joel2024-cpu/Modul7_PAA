using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SiakadKeuanganApi.Models;

[Table("ukt")]
public class Ukt
{
    [Key]
    [Column("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("mahasiswa_id")]
    public string MahasiswaId { get; set; } = string.Empty;

    [Column("nominal_ukt")]
    public decimal NominalUkt { get; set; }

    [Column("tahun_ajaran")]
    public string TahunAjaran { get; set; } = string.Empty;

    [ForeignKey("MahasiswaId")]
    public Mahasiswa? Mahasiswa { get; set; }
}