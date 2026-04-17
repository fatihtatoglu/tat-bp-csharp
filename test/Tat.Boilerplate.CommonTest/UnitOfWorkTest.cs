namespace Tat.Boilerplate.CommonTest;

using System;
using System.Data;

using Tat.Boilerplate.Common.Application.Persistence;
using Tat.Boilerplate.Common.Infrastructure.Persistence;

using Xunit;

public sealed class UnitOfWorkTest
{
    [Fact]
    public void Constructor_ShouldThrow_WhenConnectionFactoryIsNull()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new UnitOfWork(null));

        Assert.Equal("connectionFactory", exception.ParamName);
    }

    [Fact]
    public void IsActive_ShouldBeFalse_WhenUnitOfWorkHasNotStarted()
    {
        var unitOfWork = new UnitOfWork(new StubConnectionFactory(new FakeDbConnection()));

        Assert.False(unitOfWork.IsActive);
    }

    [Fact]
    public void Begin_ShouldCreateOpenConnectionAndTransaction()
    {
        var connection = new FakeDbConnection();
        var connectionFactory = new StubConnectionFactory(connection);
        var unitOfWork = new UnitOfWork(connectionFactory);

        unitOfWork.Begin();

        Assert.True(unitOfWork.IsActive);
        Assert.Same(connection, unitOfWork.Connection);
        Assert.Same(connection.Transaction, unitOfWork.Transaction);
        Assert.Equal(1, connectionFactory.CreateConnectionCount);
        Assert.True(connection.OpenCalled);
        Assert.True(connection.BeginTransactionCalled);
    }

    [Fact]
    public void Begin_ShouldDisposeConnection_WhenOpenThrows()
    {
        var connection = new FakeDbConnection
        {
            ThrowOnOpen = true,
        };

        var unitOfWork = new UnitOfWork(new StubConnectionFactory(connection));

        Assert.Throws<InvalidOperationException>(() => unitOfWork.Begin());

        Assert.True(connection.OpenCalled);
        Assert.False(connection.BeginTransactionCalled);
        Assert.True(connection.Disposed);
        Assert.False(unitOfWork.IsActive);
        Assert.Null(unitOfWork.Connection);
        Assert.Null(unitOfWork.Transaction);
    }

    [Fact]
    public void Begin_ShouldDisposeConnection_WhenBeginTransactionThrows()
    {
        var connection = new FakeDbConnection
        {
            ThrowOnBeginTransaction = true,
        };

        var unitOfWork = new UnitOfWork(new StubConnectionFactory(connection));

        Assert.Throws<InvalidOperationException>(() => unitOfWork.Begin());

        Assert.True(connection.OpenCalled);
        Assert.True(connection.BeginTransactionCalled);
        Assert.True(connection.Disposed);
        Assert.False(unitOfWork.IsActive);
        Assert.Null(unitOfWork.Connection);
        Assert.Null(unitOfWork.Transaction);
    }

    [Fact]
    public void Begin_ShouldThrow_WhenUnitOfWorkAlreadyStarted()
    {
        var unitOfWork = new UnitOfWork(new StubConnectionFactory(new FakeDbConnection()));
        unitOfWork.Begin();

        var exception = Assert.Throws<InvalidOperationException>(() => unitOfWork.Begin());

        Assert.Equal("The unit of work has already been started.", exception.Message);
    }

    [Fact]
    public void Commit_ShouldCommitAndDisposeResources()
    {
        var connection = new FakeDbConnection();
        var unitOfWork = new UnitOfWork(new StubConnectionFactory(connection));
        unitOfWork.Begin();

        unitOfWork.Commit();

        Assert.Equal(1, connection.Transaction.CommitCount);
        Assert.True(connection.Transaction.Disposed);
        Assert.True(connection.CloseCalled);
        Assert.True(connection.Disposed);
        Assert.False(unitOfWork.IsActive);
        Assert.Null(unitOfWork.Connection);
        Assert.Null(unitOfWork.Transaction);
    }

    [Fact]
    public void Commit_ShouldDisposeResources_WhenCommitThrows()
    {
        var connection = new FakeDbConnection();
        connection.Transaction.ThrowOnCommit = true;

        var unitOfWork = new UnitOfWork(new StubConnectionFactory(connection));
        unitOfWork.Begin();

        Assert.Throws<InvalidOperationException>(() => unitOfWork.Commit());

        Assert.Equal(1, connection.Transaction.CommitCount);
        Assert.True(connection.Transaction.Disposed);
        Assert.True(connection.CloseCalled);
        Assert.True(connection.Disposed);
        Assert.False(unitOfWork.IsActive);
        Assert.Null(unitOfWork.Connection);
        Assert.Null(unitOfWork.Transaction);
    }

    [Fact]
    public void Rollback_ShouldRollbackAndDisposeResources()
    {
        var connection = new FakeDbConnection();
        var unitOfWork = new UnitOfWork(new StubConnectionFactory(connection));
        unitOfWork.Begin();

        unitOfWork.Rollback();

        Assert.Equal(1, connection.Transaction.RollbackCount);
        Assert.True(connection.Transaction.Disposed);
        Assert.True(connection.CloseCalled);
        Assert.True(connection.Disposed);
        Assert.False(unitOfWork.IsActive);
        Assert.Null(unitOfWork.Connection);
        Assert.Null(unitOfWork.Transaction);
    }

    [Fact]
    public void Rollback_ShouldDisposeResources_WhenRollbackThrows()
    {
        var connection = new FakeDbConnection();
        connection.Transaction.ThrowOnRollback = true;

        var unitOfWork = new UnitOfWork(new StubConnectionFactory(connection));
        unitOfWork.Begin();

        Assert.Throws<InvalidOperationException>(() => unitOfWork.Rollback());

        Assert.Equal(1, connection.Transaction.RollbackCount);
        Assert.True(connection.Transaction.Disposed);
        Assert.True(connection.CloseCalled);
        Assert.True(connection.Disposed);
        Assert.False(unitOfWork.IsActive);
        Assert.Null(unitOfWork.Connection);
        Assert.Null(unitOfWork.Transaction);
    }

    [Fact]
    public void Commit_ShouldThrow_WhenUnitOfWorkHasNotBeenStarted()
    {
        var unitOfWork = new UnitOfWork(new StubConnectionFactory(new FakeDbConnection()));

        var exception = Assert.Throws<InvalidOperationException>(() => unitOfWork.Commit());

        Assert.Equal("The unit of work has not been started.", exception.Message);
    }

    [Fact]
    public void Rollback_ShouldThrow_WhenUnitOfWorkHasNotBeenStarted()
    {
        var unitOfWork = new UnitOfWork(new StubConnectionFactory(new FakeDbConnection()));

        var exception = Assert.Throws<InvalidOperationException>(() => unitOfWork.Rollback());

        Assert.Equal("The unit of work has not been started.", exception.Message);
    }

    [Fact]
    public void Dispose_ShouldDisposeResourcesAndPreventFurtherUse()
    {
        var connection = new FakeDbConnection();
        var unitOfWork = new UnitOfWork(new StubConnectionFactory(connection));
        unitOfWork.Begin();

        unitOfWork.Dispose();

        Assert.True(connection.Transaction.Disposed);
        Assert.True(connection.CloseCalled);
        Assert.True(connection.Disposed);
        Assert.False(unitOfWork.IsActive);
        Assert.Null(unitOfWork.Connection);
        Assert.Null(unitOfWork.Transaction);
        Assert.Throws<ObjectDisposedException>(() => unitOfWork.Begin());
    }

    [Fact]
    public void Dispose_ShouldPreventCommitAndRollback()
    {
        var unitOfWork = new UnitOfWork(new StubConnectionFactory(new FakeDbConnection()));
        unitOfWork.Begin();

        unitOfWork.Dispose();

        Assert.Throws<ObjectDisposedException>(() => unitOfWork.Commit());
        Assert.Throws<ObjectDisposedException>(() => unitOfWork.Rollback());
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

        public FakeDbTransaction Transaction { get; }

        public bool BeginTransactionCalled { get; private set; }

        public string ConnectionString { get; set; } = string.Empty;

        public int ConnectionTimeout => 0;

        public bool Disposed { get; private set; }

        public bool CloseCalled { get; private set; }

        public string Database => string.Empty;

        public bool OpenCalled { get; private set; }

        public bool ThrowOnBeginTransaction { get; init; }

        public bool ThrowOnOpen { get; init; }

        public ConnectionState State { get; private set; } = ConnectionState.Closed;

        public IDbTransaction BeginTransaction()
        {
            this.BeginTransactionCalled = true;

            if (this.ThrowOnBeginTransaction)
            {
                throw new InvalidOperationException("begin transaction failed");
            }

            return this.Transaction;
        }

        public IDbTransaction BeginTransaction(IsolationLevel il)
        {
            this.BeginTransactionCalled = true;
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

            if (this.ThrowOnOpen)
            {
                throw new InvalidOperationException("open failed");
            }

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

        public int CommitCount { get; private set; }

        public IDbConnection Connection { get; }

        public bool Disposed { get; private set; }

        public IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;

        public int RollbackCount { get; private set; }

        public bool ThrowOnCommit { get; set; }

        public bool ThrowOnRollback { get; set; }

        public void Commit()
        {
            this.CommitCount++;

            if (this.ThrowOnCommit)
            {
                throw new InvalidOperationException("commit failed");
            }
        }

        public void Dispose()
        {
            this.Disposed = true;
        }

        public void Rollback()
        {
            this.RollbackCount++;

            if (this.ThrowOnRollback)
            {
                throw new InvalidOperationException("rollback failed");
            }
        }
    }
}
