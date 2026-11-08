using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Contracts;
using Ukinee.Infrastructure.Ddd.Local.EfCore.Versioning.Domain;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Postgres.Services;

public class PostgresVersionStrategy<TTag> : IVersionStrategy<TTag>
{
    public async ValueTask<long> GetNextVersionAsync(DbContext context, CancellationToken cancellationToken)
    {
        var provider = context.Database.ProviderName;

        if (provider != "Npgsql.EntityFrameworkCore.PostgreSQL")
            throw new InvalidOperationException($"Cannot use {nameof(PostgresVersionStrategy<>)} with {provider}");

        await context.Database.OpenConnectionAsync(cancellationToken);
        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.Transaction = context.Database.CurrentTransaction?.GetDbTransaction();

        command.CommandText = $"""
                                           UPDATE "{ChangeSequenceEntryUtils<TTag>.TableName}" 
                                           SET {nameof(ChangeSequenceEntry.Value)} = {nameof(ChangeSequenceEntry.Value)} + 1 
                                           WHERE {nameof(ChangeSequenceEntry.Tag)} = @tag 
                                           RETURNING {nameof(ChangeSequenceEntry.Value)};
                               """;

        var param = command.CreateParameter();
        param.ParameterName = "@tag";
        param.Value = ChangeSequenceEntryUtils<TTag>.Key;

        command.Parameters.Add(param);

        var result = await command.ExecuteScalarAsync(cancellationToken);

        if (result == null || result == DBNull.Value)
        {
            throw new InvalidOperationException($"Sequence for tag '{typeof(TTag).Name}' was not seeded in {ChangeSequenceEntryUtils<TTag>.TableName} table.");
        }

        return Convert.ToInt64(result);
    }
}
