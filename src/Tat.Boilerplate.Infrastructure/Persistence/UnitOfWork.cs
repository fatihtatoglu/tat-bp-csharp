namespace Tat.Boilerplate.Infrastructure.Persistence;

using System;
using System.Data;

using Tat.Boilerplate.Application.Persistence;
using Tat.Boilerplate.SharedKernel.Validation;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IDbConnectionFactory connectionFactory;
    private bool disposed;

    public UnitOfWork(IDbConnectionFactory connectionFactory)
    {
        connectionFactory.ThrowIfNull(nameof(connectionFactory));

        this.connectionFactory = connectionFactory;
    }

    public bool IsActive
    {
        get
        {
            return this.Connection != null && this.Transaction != null;
        }
    }

    public IDbConnection Connection { get; private set; }

    public IDbTransaction Transaction { get; private set; }

    public void Begin()
    {
        this.ThrowIfDisposed();

        if (this.Transaction != null)
        {
            throw new InvalidOperationException("The unit of work has already been started.");
        }

        try
        {
            this.Connection = this.connectionFactory.CreateConnection();
            this.Connection.Open();
            this.Transaction = this.Connection.BeginTransaction();
        }
        catch
        {
            this.DisposeResources();
            throw;
        }
    }

    public void Commit()
    {
        this.ThrowIfDisposed();

        if (this.Transaction == null)
        {
            throw new InvalidOperationException("The unit of work has not been started.");
        }

        try
        {
            this.Transaction.Commit();
        }
        finally
        {
            if (this.Connection.State != ConnectionState.Closed)
            {
                this.Connection.Close();
            }

            this.DisposeResources();
        }
    }

    public void Rollback()
    {
        this.ThrowIfDisposed();

        if (this.Transaction == null)
        {
            throw new InvalidOperationException("The unit of work has not been started.");
        }

        try
        {
            this.Transaction.Rollback();
        }
        finally
        {
            if (this.Connection.State == ConnectionState.Open)
            {
                this.Connection.Close();
            }

            this.DisposeResources();
        }
    }

    public void Dispose()
    {
        if (this.disposed)
        {
            return;
        }

        this.DisposeResources();
        GC.SuppressFinalize(this);
    }

    private void DisposeResources()
    {
        try
        {
            if (this.Transaction != null)
            {
                this.Transaction.Dispose();
            }
        }
        catch (Exception)
        {
            // Dispose is best effort; cleanup failures must not hide commit, rollback, or dispose callers.
        }

        try
        {
            if (this.Connection != null && this.Connection.State != ConnectionState.Closed)
            {
                this.Connection.Close();
            }

            if (this.Connection != null)
            {
                this.Connection.Dispose();
            }
        }
        catch (Exception)
        {
            // Dispose is best effort; cleanup failures must not hide commit, rollback, or dispose callers.
        }

        this.Transaction = null;
        this.Connection = null;
        this.disposed = true;
    }

    private void ThrowIfDisposed()
    {
        if (this.disposed)
        {
            throw new ObjectDisposedException(nameof(UnitOfWork));
        }
    }
}
