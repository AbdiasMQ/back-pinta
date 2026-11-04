using Pinta.DAL.interfaces.Posts;
namespace Pinta.DAL.EntityFramework.Posts;

public class EFCommentRepository : ICommentRepository
{
    private PintaDbContext dbContext;
    public EFCommentRepository(PintaDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
}