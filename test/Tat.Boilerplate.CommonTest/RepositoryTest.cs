namespace Tat.Boilerplate.CommonTest;

using System;
using System.Data;
using System.Threading;

using Tat.Boilerplate.Common.Application.Persistence;
using Tat.Boilerplate.Common.Infrastructure.Persistence;

using Xunit;

public sealed class RepositoryTest
{
    [Fact]
    public void Constructor_ShouldThrow_WhenConnectionFactoryIsNull()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new TestRepository(null, new StubUnitOfWork()));

        Assert.Equal("connectionFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenUnitOfWorkIsNull()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new TestRepository(new StubConnectionFactory(new FakeDbConnection()), null));

        Assert.Equal("unitOfWork", exception.ParamName);
    }

    [Fact]
    public void UseConnection_ShouldOpenCloseAndDisposeNewConnection_WhenUnitOfWorkIsInactive()
    {
        var connection = new FakeDbConnection
        {
            ConnectionString = "read-connection",
        };

        var repository = new TestRepository(
            new StubConnectionFactory(connection),
            new StubUnitOfWork());

        var result = repository.UseConnectionAndReadConnectionString(CancellationToken.None);

        Assert.Equal("read-connection", result);
        Assert.True(connection.OpenCalled);
        Assert.True(connection.CloseCalled);
        Assert.True(connection.Disposed);
    }

    [Fact]
    public void UseConnection_ShouldUseUnitOfWorkConnection_WhenUnitOfWorkIsActive()
    {
        var unitOfWorkConnection = new FakeDbConnection
        {
            ConnectionString = "uow-connection",
        };

        var unitOfWork = new StubUnitOfWork
        {
            IsActive = true,
            Connection = unitOfWorkConnection,
            Transaction = unitOfWorkConnection.Transaction,
        };

        var repositoryFactoryConnection = new FakeDbConnection();
        var connectionFactory = new StubConnectionFactory(repositoryFactoryConnection);
        var repository = new TestRepository(connectionFactory, unitOfWork);

        var result = repository.UseConnectionAndReadConnectionString(CancellationToken.None);

        Assert.Equal("uow-connection", result);
        Assert.Equal(0, connectionFactory.CreateConnectionCount);
        Assert.False(unitOfWorkConnection.OpenCalled);
        Assert.False(unitOfWorkConnection.CloseCalled);
        Assert.False(unitOfWorkConnection.Disposed);
    }

    [Fact]
    public void UseConnection_ShouldPassNullTransaction_WhenUnitOfWorkIsInactive()
    {
        var repository = new TestRepository(
            new StubConnectionFactory(new FakeDbConnection()),
            new StubUnitOfWork());

        var transactionWasNull = repository.UseConnectionAndCheckTransactionIsNull(CancellationToken.None);

        Assert.True(transactionWasNull);
    }

    [Fact]
    public void UseConnection_ShouldPassUnitOfWorkTransaction_WhenUnitOfWorkIsActive()
    {
        var connection = new FakeDbConnection();
        var transaction = connection.Transaction;
        var repository = new TestRepository(
            new StubConnectionFactory(new FakeDbConnection()),
            new StubUnitOfWork
            {
                IsActive = true,
                Connection = connection,
                Transaction = transaction,
            });

        var result = repository.UseConnectionAndCheckTransactionReferenceEquals(transaction, CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public void UseConnection_ShouldDisposeConnection_WhenActionThrows()
    {
        var connection = new FakeDbConnection();
        var repository = new TestRepository(
            new StubConnectionFactory(connection),
            new StubUnitOfWork());

        Assert.Throws<InvalidOperationException>(() => repository.UseConnectionAndThrow(CancellationToken.None));

        Assert.True(connection.CloseCalled);
        Assert.True(connection.Disposed);
    }

    [Fact]
    public void UseConnection_ShouldThrow_WhenCancellationRequested()
    {
        var connection = new FakeDbConnection();
        var connectionFactory = new StubConnectionFactory(connection);
        var repository = new TestRepository(connectionFactory, new StubUnitOfWork());
        using var source = new CancellationTokenSource();
        source.Cancel();

        Assert.Throws<OperationCanceledException>(() => repository.UseConnectionAndReadConnectionString(source.Token));

        Assert.Equal(0, connectionFactory.CreateConnectionCount);
        Assert.False(connection.OpenCalled);
    }

    [Fact]
    public void UseConnection_ShouldForwardCancellationToken()
    {
        var repository = new TestRepository(
            new StubConnectionFactory(new FakeDbConnection()),
            new StubUnitOfWork());
        using var source = new CancellationTokenSource();

        var tokenMatches = repository.UseConnectionAndCheckCancellationToken(source.Token);

        Assert.True(tokenMatches);
    }

    [Fact]
    public void UseConnection_ShouldSupportWriteFlow_WithUnitOfWorkConnectionAndTransaction_WhenUnitOfWorkIsActive()
    {
        var connection = new FakeDbConnection();
        var transaction = connection.Transaction;
        var repository = new TestRepository(
            new StubConnectionFactory(new FakeDbConnection()),
            new StubUnitOfWork
            {
                IsActive = true,
                Connection = connection,
                Transaction = transaction,
            });

        repository.UseConnectionAndWriteMarker("written", CancellationToken.None);

        Assert.Equal("written", repository.LastMarker);
        Assert.Same(connection, repository.LastConnection);
        Assert.Same(transaction, repository.LastTransaction);
    }

    [Fact]
    public void UseConnection_ShouldSupportWriteFlow_WithoutUnitOfWork_WhenInactive()
    {
        var factoryConnection = new FakeDbConnection();
        var repository = new TestRepository(
            new StubConnectionFactory(factoryConnection),
            new StubUnitOfWork());

        repository.UseConnectionAndWriteMarker("written", CancellationToken.None);

        Assert.Equal("written", repository.LastMarker);
        Assert.Same(factoryConnection, repository.LastConnection);
        Assert.Null(repository.LastTransaction);
        Assert.True(factoryConnection.OpenCalled);
        Assert.True(factoryConnection.CloseCalled);
    }

    [Fact]
    public void UseConnection_ShouldThrow_WhenCancellationRequested_ForWriteFlow()
    {
        var factoryConnection = new FakeDbConnection();
        var repository = new TestRepository(
            new StubConnectionFactory(factoryConnection),
            new StubUnitOfWork());
        using var source = new CancellationTokenSource();
        source.Cancel();

        Assert.Throws<OperationCanceledException>(() => repository.UseConnectionAndWriteMarker("written", source.Token));

        Assert.Equal(string.Empty, repository.LastMarker);
        Assert.False(factoryConnection.OpenCalled);
    }

    [Fact]
    public void UseConnection_ShouldForwardCancellationToken_ForWriteFlow()
    {
        var repository = new TestRepository(
            new StubConnectionFactory(new FakeDbConnection()),
            new StubUnitOfWork());
        using var source = new CancellationTokenSource();

        var tokenMatches = repository.UseConnectionAndCheckWriteCancellationToken(source.Token);

        Assert.True(tokenMatches);
    }

    [Fact]
    public void UseConnection_ShouldReturnDelegateResult_ForWriteFlow()
    {
        var repository = new TestRepository(
            new StubConnectionFactory(new FakeDbConnection()),
            new StubUnitOfWork());

        var result = repository.UseConnectionAndReturnFromWrite("ok", CancellationToken.None);

        Assert.Equal("ok", result);
    }

    private sealed class TestRepository : Repository
    {
        public TestRepository(IDbConnectionFactory connectionFactory, IUnitOfWork unitOfWork)
            : base(connectionFactory, unitOfWork)
        {
        }

        public IDbConnection LastConnection { get; private set; }

        public string LastMarker { get; private set; } = string.Empty;

        public IDbTransaction LastTransaction { get; private set; }

        public string UseConnectionAndReadConnectionString(CancellationToken cancellationToken)
        {
            return this.UseConnection((connection, _, _) => connection.ConnectionString, cancellationToken);
        }

        public bool UseConnectionAndCheckTransactionIsNull(CancellationToken cancellationToken)
        {
            return this.UseConnection((_, transaction, _) => transaction == null, cancellationToken);
        }

        public bool UseConnectionAndCheckTransactionReferenceEquals(IDbTransaction transaction, CancellationToken cancellationToken)
        {
            return this.UseConnection((_, currentTransaction, _) => ReferenceEquals(transaction, currentTransaction), cancellationToken);
        }

        public bool UseConnectionAndCheckCancellationToken(CancellationToken cancellationToken)
        {
            return this.UseConnection((_, _, currentCancellationToken) => currentCancellationToken == cancellationToken, cancellationToken);
        }

        public void UseConnectionAndThrow(CancellationToken cancellationToken)
        {
            this.UseConnection((_, _, _) => throw new InvalidOperationException("read failed"), cancellationToken);
        }

        public void UseConnectionAndWriteMarker(string marker, CancellationToken cancellationToken)
        {
            this.UseConnection((connection, transaction, _) =>
            {
                this.LastConnection = connection;
                this.LastTransaction = transaction;
                this.LastMarker = marker;
            }, cancellationToken);
        }

        public bool UseConnectionAndCheckWriteCancellationToken(CancellationToken cancellationToken)
        {
            return this.UseConnection((_, _, currentCancellationToken) => currentCancellationToken == cancellationToken, cancellationToken);
        }

        public string UseConnectionAndReturnFromWrite(string value, CancellationToken cancellationToken)
        {
            return this.UseConnection((_, _, _) => value, cancellationToken);
        }
    }

    private sealed class StubUnitOfWork : IUnitOfWork
    {
        public bool IsActive { get; set; }

        public IDbConnection Connection { get; set; }

        public IDbTransaction Transaction { get; set; }

        public void Begin()
        {
            throw new NotSupportedException();
        }

        public void Commit()
        {
            throw new NotSupportedException();
        }

        public void Dispose()
        {
        }

        public void Rollback()
        {
            throw new NotSupportedException();
        }
    }

    private sealed class StubConnectionFactory : IDbConnectionFactory
    {
        private readonly IDbConnection connection;

        public StubConnectionFactory(IDbConnection connection)
        {
            this.connection = connection;
        }

        public int CreateConnectionCount { get; private set; }

        public IDbConnection CreateConnection()
        {
            this.CreateConnectionCount++;
            return this.connection;
        }
    }

    private sealed class FakeDbConnection : IDbConnection
    {
        public FakeDbConnection()
        {
            this.Transaction = new FakeDbTransaction(this);
        }

        public string ConnectionString { get; set; } = string.Empty;

        public int ConnectionTimeout => 0;

        public string Database => string.Empty;

        public ConnectionState State { get; private set; } = ConnectionState.Closed;

        public bool Disposed { get; private set; }

        public bool CloseCalled { get; private set; }

        public bool OpenCalled { get; private set; }

        public FakeDbTransaction Transaction { get; }

        public IDbTransaction BeginTransaction()
        {
            return this.Transaction;
        }

        public IDbTransaction BeginTransaction(IsolationLevel il)
        {
            return this.Transaction;
        }

        public void ChangeDatabase(string databaseName)
        {
            throw new NotSupportedException();
        }

        public void Close()
        {
            this.CloseCalled = true;
            this.State = ConnectionState.Closed;
        }

        public IDbCommand CreateCommand()
        {
            throw new NotSupportedException();
        }

        public void Open()
        {
            this.OpenCalled = true;
            this.State = ConnectionState.Open;
        }

        public void Dispose()
        {
            this.Disposed = true;
            this.State = ConnectionState.Closed;
        }
    }

    private sealed class FakeDbTransaction : IDbTransaction
    {
        public FakeDbTransaction(IDbConnection connection)
        {
            this.Connection = connection;
        }

        public IDbConnection Connection { get; }

        public IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;

        public void Commit()
        {
        }

        public void Dispose()
        {
        }

        public void Rollback()
        {
        }
    }
}
