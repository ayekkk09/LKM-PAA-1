using System.ComponentModel.DataAnnotations.Schema;

[Table("transactions")]
public class Transaksi
{
    [Column("id")]
    public int Id { get; set; }

    [Column("product_id")]
    public int Product_Id { get; set; }

    [ForeignKey("Product_Id")] 
    public Produk Produk { get; set; }

    [Column("jumlah")]
    public int Jumlah { get; set; }

    [Column("total_harga")]
    public int Total_Harga { get; set; }

    [Column("created_at")]
    public DateTime Created_At { get; set; }

    [Column("updated_at")]
    public DateTime Updated_At { get; set; }
}