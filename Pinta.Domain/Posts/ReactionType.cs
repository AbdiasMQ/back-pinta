namespace Pinta.Domain.Posts;

public class ReactionType
{
    private int id;
    private string like = string.Empty;
    private string dislike = string.Empty;

    public int Id { get => id; set => id = value; }
    public string Like { get => like; set => like = value; }
    public string Dislike { get => dislike; set => dislike = value; }
}