namespace Tat.Boilerplate.Common.Application.Persistence;

using System.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}