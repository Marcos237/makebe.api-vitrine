using api.makebe.vitrine.Domain.Entities;
using api.makebe.vitrine.Domain.Repositories;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System.Data;

namespace api.makebe.vitrine.Infrastructure.Repositories;

public sealed class ServicosVitrineRepository : IServicosVitrineRepository
{
    private readonly string _connection;

    public ServicosVitrineRepository(IConfiguration configuration)
    {
        _connection = configuration.GetConnectionString("VitrineConnection") ?? string.Empty;
    }

    public async Task<IReadOnlyCollection<ServicosVitrine>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
                           SELECT
                               Id,
                               Titulo,
                               Subtitulo,
                               Texto,
                               Categoria,
                               UrlImagem,
                               DataCadastro,
                               Status
                           FROM ServicosVitrine
                           WHERE Status = b'1';";

        using IDbConnection db = new MySqlConnection(_connection);
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var items = await db.QueryAsync<ServicosVitrine>(command);
        return items.ToArray();
    }
}
