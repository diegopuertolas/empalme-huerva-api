using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Repositories.Data;

public interface IDbConnectionFactory
{
    Task<SqlConnection> CreateOpenConnection();
}