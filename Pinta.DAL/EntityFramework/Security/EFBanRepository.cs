using Microsoft.EntityFrameworkCore;
using Pinta.DAL.interfaces.Security;
using Pinta.Domain.Security;

namespace Pinta.DAL.EntityFramework.Security;

public class EFBanRepository : IBanRepository
{
    private PintaDbContext dbContext;

    public EFBanRepository(PintaDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<bool> Create(Ban ban, CancellationToken cancellationToken = default)
    {
        await dbContext.Bans.AddAsync(ban, cancellationToken);
        return true;
    }

    public async Task<List<Ban>> GetAll(CancellationToken cancellationToken = default)
    {
        return await dbContext.Bans
            .Include(b => b.User)
            .ToListAsync(cancellationToken);
    }

    public async Task<Ban?> GetById(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Bans
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<Ban?> GetByUserId(int userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Bans
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.UserId == userId, cancellationToken);
    }

    public async Task<bool> Update(Ban ban, CancellationToken cancellationToken = default)
    {
        dbContext.Bans.Update(ban);
        return true;
    }

    public async Task<bool> Delete(int id, CancellationToken cancellationToken = default)
    {
        Ban? ban = await GetById(id, cancellationToken);

        if (ban is null)
        {
            return false;
        }

        dbContext.Bans.Remove(ban);
        return true;
    }
}