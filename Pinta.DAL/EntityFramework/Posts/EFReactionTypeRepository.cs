using Pinta.DAL.interfaces.Posts;
namespace Pinta.DAL.EntityFramework.Posts;

public class EFReactionTypeRepository : IReactionTypeRepository
{
    private PintaDbContext dbContext;
    public EFReactionTypeRepository(PintaDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
}