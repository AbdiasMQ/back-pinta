public class PostDTO
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreationDate { get; set; }
    public string? UrlImage { get; set; } = "";
    public string? Game { get; set; }
}