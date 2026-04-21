namespace Tat.Boilerplate.Test;

using System;
using System.Threading;

public abstract class BaseTest : IDisposable
{
    private readonly CancellationTokenSource tokenSource;

    protected BaseTest()
    {
        this.tokenSource = new CancellationTokenSource();
    }

    public CancellationToken GetCancellationToken(bool shouldCancel = false)
    {
        if (shouldCancel)
        {
            this.tokenSource.Cancel();
        }

        return this.tokenSource.Token;
    }

    public void CancelToken()
    {
        this.tokenSource.Cancel();
    }

    public void Dispose()
    {
        this.Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            this.tokenSource.Dispose();
        }
    }
}
