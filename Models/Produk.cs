using System.ComponentModel.DataAnnotations.Schema;

[Table("products")]
public class Produk
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nama")]
    public string Nama { get; set; }

    [Column("harga")]
    public int Harga { get; set; }

    [Column("stok")]
    public int Stok { get; set; }

    [Column("kategori_id")]
    public int Kategori_Id { get; set; }

    public Kategori Kategori { get; set; }

    [Column("created_at")]
    public DateTime Created_At { get; set; }

    [Column("updated_at")]
    public DateTime Updated_At { get; set; }
}