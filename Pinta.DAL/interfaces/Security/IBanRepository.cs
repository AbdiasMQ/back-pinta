
using Pinta.Domain.Security;

namespace Pinta.DAL.interfaces.Security;

public interface IBanRepository
{
    Task<bool> Create(Ban ban, CancellationToken cancellationToken = default);

    Task<List<Ban>> GetAll(CancellationToken cancellationToken = default);

    Task<Ban?> GetById(int id, CancellationToken cancellationToken = default);

    Task<Ban?> GetByUserId(int userId, CancellationToken cancellationToken = default);

    Task<bool> Update(Ban ban, CancellationToken cancellationToken = default);

    Task<bool> Delete(int id, CancellationToken cancellationToken = default);
}

