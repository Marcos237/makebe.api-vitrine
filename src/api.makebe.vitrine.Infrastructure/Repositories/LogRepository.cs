using api.makebe.virine.infra.crosscutting.infrastructure.Enum;
using api.makebe.vitrine.Domain.Repositories;
using api.makebesession.infra.crosscutting.infrastructure.Entidades;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using Newtonsoft.Json;
using System.Data;

namespace api.makebesession.infra.crosscutting.infrastructure.Repository
{
    public class LogRepository : ILogRepository
    {
        private readonly string _conection;

        public LogRepository(IConfiguration configuration)
        {
            _conection = configuration.GetConnectionString("LogConnection") ?? string.Empty;
        }

        public async Task<bool> Gravarlog(Log log)
        {
            using IDbConnection db = new MySqlConnection(_conection);

            const string sql = @"INSERT INTO Log (Metodo, Mensagem, Objeto, DataCadastro, Usuario, Request, CamposValidados, Tipo)
                       VALUES (@Metodo, @Mensagem, @Objeto, @DataCadastro, @Usuario, @Request, @CamposValidados, @Tipo)";

            return await db.ExecuteAsync(sql, log) > 0;
        }

        public Task<bool> CriarLog(Log log)
        {
            return Gravarlog(log);
        }

        public async Task<bool> MontarLog(object Modelo, string mensagem, string metodo, object camposValidados, TipoLog tipoLog, string usuario, string request)
        {
            var log = new Log
            {
                Metodo = metodo?.Length > 100
                    ? metodo.Substring(0, 100)
                    : metodo,
                Mensagem = mensagem,
                Objeto = JsonConvert.SerializeObject(Modelo),
                DataCadastro = DateTime.UtcNow,
                Usuario = usuario,
                Request = request,
                CamposValidados = await ValidarObjetos(camposValidados),
                Tipo = await RetornarTipoLog(tipoLog)
            };

            return await CriarLog(log);
        }

        public Task<string> ValidarObjetos(object Modelo)
        {
            return Task.FromResult(JsonConvert.SerializeObject(Modelo));
        }

        public Task<string> RetornarTipoLog(TipoLog tipoLog)
        {
            return Task.FromResult(tipoLog.ToString());
        }
    }
}
