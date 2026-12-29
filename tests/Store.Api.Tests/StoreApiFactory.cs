using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Store.Application.Abstractions;
using Store.Domain.Common;

namespace Store.Api.Tests;

/// <summary>Sobe a API real com um arquivo SQLite temporário.</summary>
public sealed class StoreApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"store-{Guid.NewGuid():N}.db");

    public RecordingHandler Events { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Store", $"Data Source={_databasePath}");
        builder.ConfigureTestServices(services => services.AddSingleton<IDomainEventHandler>(Events));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        File.Delete(_databasePath);
    }
}

public sealed class RecordingHandler : IDomainEventHandler
{
    public List<IDomainEvent> Received { get; } = [];

    public Task HandleAsync(IDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        Received.Add(domainEvent);
        return Task.CompletedTask;
    }
}
