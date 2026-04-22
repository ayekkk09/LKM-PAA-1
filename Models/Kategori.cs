using System.ComponentModel.DataAnnotations.Schema;

[Table("categories")]
public class Kategori
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nama")]
    public string Nama { get; set; }

    [Column("created_at")]
    public DateTime Created_At { get; set; }

    [Column("updated_at")]
    public DateTime Updated_At { get; set; }
}