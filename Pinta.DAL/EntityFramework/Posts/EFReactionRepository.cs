using Pinta.DAL.interfaces.Posts;
namespace Pinta.DAL.EntityFramework.Posts;

public class EFReactionRepository : IReactionRepository
{
    private PintaDbContext dbContext;
    public EFReactionRepository(PintaDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
}