using Microsoft.EntityFrameworkCore;

public class DbContextApp : DbContext
{
    public DbContextApp(DbContextOptions<DbContextApp> options) : base(options) { }

    public DbSet<Produk> Produk { get; set; }
    public DbSet<Kategori> Kategori { get; set; }
    public DbSet<Transaksi> Transaksi { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produk>()
            .HasOne(p => p.Kategori)
            .WithMany()
            .HasForeignKey(p => p.Kategori_Id);

        modelBuilder.Entity<Transaksi>()
            .HasOne(t => t.Produk)
            .WithMany()
            .HasForeignKey(t => t.Product_Id);
    }
}