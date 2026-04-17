namespace Tat.Boilerplate.Common.Application.Persistence;

using System;
using System.Data;

public interface IUnitOfWork : IDisposable
{
    bool IsActive { get; }

    IDbConnection Connection { get; }

    IDbTransaction Transaction { get; }

    void Begin();

    void Commit();

    void Rollback();
}
