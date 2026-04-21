namespace Tat.Boilerplate.Application.Persistence;

using System.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
