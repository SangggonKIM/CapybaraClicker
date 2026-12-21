using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;


[Table("notices")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("title")] public string Title { get; set; }
}