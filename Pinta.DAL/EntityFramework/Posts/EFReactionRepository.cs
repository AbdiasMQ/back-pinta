using Microsoft.EntityFrameworkCore;
using Pinta.DAL.interfaces.Posts;
using Pinta.Domain.Posts;

namespace Pinta.DAL.EntityFramework.Posts;

public class EFReactionRepository : IReactionRepository
{
    private PintaDbContext dbContext;

    public EFReactionRepository(PintaDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<Reaction?> GetByUserAndPost(int userId, int postId)
    {
        return await dbContext.Reactions.FirstOrDefaultAsync(
            reaction => reaction.UserId == userId &&
                        reaction.PostId == postId);
    }

    public async Task<bool> Create(Reaction reaction)
    {
        await dbContext.Reactions.AddAsync(reaction);
        return true;
    }

    public void Update(Reaction reaction)
    {
        dbContext.Reactions.Update(reaction);
    }

    public async Task<(int likes, int dislikes)> GetCountsByPost(int postId)
    {
        int likes = await dbContext.Reactions.CountAsync(
            reaction => reaction.PostId == postId &&
                        reaction.ReactionType == ReactionType.Like);

        int dislikes = await dbContext.Reactions.CountAsync(
            reaction => reaction.PostId == postId &&
                        reaction.ReactionType == ReactionType.Dislike);

        return (likes, dislikes);

    }
        public void Delete(Reaction reaction)
    {
        dbContext.Reactions.Remove(reaction);
    }
}