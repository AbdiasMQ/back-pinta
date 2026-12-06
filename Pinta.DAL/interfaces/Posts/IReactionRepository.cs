
using Pinta.Domain.Posts;

namespace Pinta.DAL.interfaces.Posts;

public interface IReactionRepository
{
    Task<Reaction?> GetByUserAndPost(int userId, int postId);

    Task<bool> Create(Reaction reaction);

    void Update(Reaction reaction);

    void Delete(Reaction reaction);

    Task<(int likes, int dislikes)> GetCountsByPost(int postId);
}
