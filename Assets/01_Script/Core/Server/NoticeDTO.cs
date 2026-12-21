using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;


[Table("notices")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("title")] public string Title { get; set; }

    // 공지 종류 문자열(Notice, Event, Update). NoticeTypeParser로 NoticeType으로 바꾼다
    [Column("type")] public string Type { get; set; }

    // 공지 내용
    [Column("description")] public string Description { get; set; }
}