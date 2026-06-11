using api.makebe.vitrine.Domain.Entities;
using api.makebe.vitrine.Domain.Repositories;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System.Data;

namespace api.makebe.vitrine.Infrastructure.Repositories;

public sealed class ContatoVitrineRepository : IContatoVitrineRepository
{
    private readonly string _connection;

    public ContatoVitrineRepository(IConfiguration configuration)
    {
        _connection = configuration.GetConnectionString("VitrineConnection") ?? string.Empty;
    }

    public async Task<List<ContatoVitrine>> ListarContatosAsync(CancellationToken cancellationToken = default)
    {
        const string sql = @"
                           SELECT
                               Id,
                               Titulo,
                               Descricao
                           FROM ContatoVitrine
                           WHERE Ativo = 1;";

        using IDbConnection db = new MySqlConnection(_connection);
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var contatos = await db.QueryAsync<ContatoVitrine>(command);
        return contatos.ToList();
    }
}
