using System.Data.Common;

namespace LMS.BuildingBlocks.Infrastructure.Database;

public interface IDatabaseConnectionFactory
{
    Task<DbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
