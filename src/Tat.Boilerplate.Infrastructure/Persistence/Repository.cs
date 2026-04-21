namespace Tat.Boilerplate.Infrastructure.Persistence;

using System;
using System.Data;
using System.Threading;

using Tat.Boilerplate.Application.Persistence;
using Tat.Boilerplate.SharedKernel.Validation;

public abstract class Repository
{
    private readonly IDbConnectionFactory connectionFactory;
    private readonly IUnitOfWork unitOfWork;

    protected Repository(IDbConnectionFactory connectionFactory, IUnitOfWork unitOfWork)
    {
        connectionFactory.ThrowIfNull(nameof(connectionFactory));
        unitOfWork.ThrowIfNull(nameof(unitOfWork));

        this.connectionFactory = connectionFactory;
        this.unitOfWork = unitOfWork;
    }

    protected TResult UseConnection<TResult>(Func<IDbConnection, IDbTransaction, CancellationToken, TResult> action, CancellationToken cancellationToken)
    {
        action.ThrowIfNull(nameof(action));
        cancellationToken.ThrowIfCancellationRequested();

        if (this.unitOfWork.IsActive)
        {
            return action(this.unitOfWork.Connection, this.unitOfWork.Transaction, cancellationToken);
        }

        using var connection = this.connectionFactory.CreateConnection();
        try
        {
            connection.Open();
            return action(connection, null, cancellationToken);
        }
        finally
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
    }

    protected void UseConnection(Action<IDbConnection, IDbTransaction, CancellationToken> action, CancellationToken cancellationToken)
    {
        action.ThrowIfNull(nameof(action));
        cancellationToken.ThrowIfCancellationRequested();

        if (this.unitOfWork.IsActive)
        {
            action(this.unitOfWork.Connection, this.unitOfWork.Transaction, cancellationToken);
            return;
        }

        using var connection = this.connectionFactory.CreateConnection();
        try
        {
            connection.Open();
            action(connection, null, cancellationToken);
        }
        finally
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
    }
}
