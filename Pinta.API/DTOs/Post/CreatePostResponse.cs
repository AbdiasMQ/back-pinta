public class CreatePostResponse
{
    public int id { get; set; }
    public string title { get; set; } = "";
    public string body { get; set; } = "";
    public string? game { get; set; }
    public string? image { get; set; }
}