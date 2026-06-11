using api.makebe.virine.infra.crosscutting.infrastructure.Enum;
using api.makebesession.infra.crosscutting.infrastructure.Entidades;

namespace api.makebe.vitrine.Domain.Repositories
{
    public interface ILogRepository
    {
        Task<bool> Gravarlog(Log log);
        Task<bool> CriarLog(Log log);
        Task<bool> MontarLog(object Modelo, string mensagem, string metodo, object camposValidados, TipoLog tipoLog,
            string usuario, string request);
        Task<string> ValidarObjetos(object Modelo);
        Task<string> RetornarTipoLog(TipoLog tipoLog);
    }
}
