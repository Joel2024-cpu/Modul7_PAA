using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Mahasiswa> Mahasiswas => Set<Mahasiswa>();
    public DbSet<Ukt> Ukt => Set<Ukt>();
    public DbSet<Tagihan> Tagihans => Set<Tagihan>();
    public DbSet<RiwayatPembayaran> RiwayatPembayarans => Set<RiwayatPembayaran>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tagihan>()
            .HasIndex(t => t.MahasiswaId);

        modelBuilder.Entity<RiwayatPembayaran>()
            .HasIndex(r => r.MahasiswaId);

    }
}