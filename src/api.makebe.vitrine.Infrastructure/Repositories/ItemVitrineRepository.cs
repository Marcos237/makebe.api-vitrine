using api.makebe.vitrine.Domain.Entities;
using api.makebe.vitrine.Domain.Repositories;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System.Data;

namespace api.makebe.vitrine.Infrastructure.Repositories;

public sealed class ItemVitrineRepository : IItemVitrineRepository
{
    private readonly string _connection;

    public ItemVitrineRepository(IConfiguration configuration)
    {
        _connection = configuration.GetConnectionString("VitrineConnection") ?? string.Empty;
    }

    public async Task<IReadOnlyCollection<ItemVitrine>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           SELECT
                               Id,
                               IdSessao,
                               Titulo,
                               Subtitulo,
                               Texto,
                               DataCadastro,
                               Status
                           FROM ItemVitrine
                           WHERE Status = b'1';
                           """;

        using IDbConnection db = new MySqlConnection(_connection);
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var items = await db.QueryAsync<ItemVitrine>(command);
        return items.ToArray();
    }
}
