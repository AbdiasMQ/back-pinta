public class CreatePostRequest
{
    public string title { get; set; } = "";

    public string body { get; set; } = "";

    public string game { get; set; } ="";

    public IFormFile? file { get; set; }
}