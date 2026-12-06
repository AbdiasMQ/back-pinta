using Pinta.Domain.Posts;

namespace Pinta.API.DTOs;
public class CreateReactionRequest
{
    public int PostId { get; set; }
    public ReactionType ReactionType { get; set; }
}