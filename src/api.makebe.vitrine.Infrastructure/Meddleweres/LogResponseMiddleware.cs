using api.makebe.virine.infra.crosscutting.infrastructure.Enum;
using api.makebe.vitrine.CrossCutting.Shared.Constants;
using api.makebe.vitrine.CrossCutting.Shared.Helpers;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using api.makebe.vitrine.Domain.Repositories;
using api.makebe.vitrine.infra.crosscutting.Notifications;
using api.makebe.vitrine.infra.crosscutting.Notifications.Interfaces;
using lib.makebe.applications.Security;
using lib.makebe.domain.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Api.makebe.vitrine.Middleware
{
    public class LogResponseMiddleware
    {
        private readonly RequestDelegate _next;

        public LogResponseMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var jwtDecode = new JWTDecode();
            var notificationContext = context.RequestServices.GetRequiredService<INotificationContext>();
            var logRepository = context.RequestServices.GetRequiredService<ILogRepository>();
            var originalBodyStream = context.Response.Body;
            var responseBodyStream = new MemoryStream();

            context.Response.Body = responseBodyStream;

            var url = UriHelper.GetDisplayUrl(context.Request);
            var identity = context.User?.Identity;

            if (identity != null)
            {
                jwtDecode = await IdentityExtensions.DecodificarJWT(identity);
            }

            var request = context.Request.Method;

            try
            {
                await _next(context);
                responseBodyStream.Seek(0, SeekOrigin.Begin);

                var statusCode = context.Response.StatusCode;
                if (statusCode != StatusCodes.Status204NoContent)
                {
                    var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
                    var mensagem = VerificarTipoMensagem(statusCode);
                    var tipoStatus = VerificarTipoLog(statusCode);
                    var notificationResult = VerificarValidacao(notificationContext.Notifications);

                    await logRepository.MontarLog(
                        responseBody,
                        mensagem,
                        url,
                        notificationResult,
                        tipoStatus,
                        jwtDecode?.UsuarioId ?? string.Empty,
                        request ?? string.Empty);

                    responseBodyStream.Seek(0, SeekOrigin.Begin);
                    await responseBodyStream.CopyToAsync(originalBodyStream);
                }
                else
                {
                    responseBodyStream.Seek(0, SeekOrigin.Begin);
                    await responseBodyStream.CopyToAsync(originalBodyStream);
                }
            }
            catch (Exception ex)
            {
                await logRepository.MontarLog(
                    ex,
                    ex.Message,
                    url,
                    new List<Notification>(),
                    TipoLog.Error,
                    jwtDecode?.UsuarioId ?? string.Empty,
                    request ?? string.Empty);

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                var respostaErro = ApiResponse<Exception>.Error(ex.Message,notificationContext.Notifications);

                var respostaErroJson = JsonConvert.SerializeObject(respostaErro);
                await context.Response.WriteAsync(respostaErroJson);
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }

        private string VerificarTipoMensagem(int statusCode)
        {
            if (statusCode == StatusCodes.Status200OK ||
                statusCode == StatusCodes.Status201Created ||
                statusCode == StatusCodes.Status204NoContent)
            {
                return $"{statusCode}/{LogConstant.MensagemSuccess}";
            }

            return $"{statusCode}/{LogConstant.MensagemInformation}";
        }

        private TipoLog VerificarTipoLog(int statusCode)
        {
            if (statusCode == StatusCodes.Status200OK ||
                statusCode == StatusCodes.Status201Created ||
                statusCode == StatusCodes.Status204NoContent)
            {
                return TipoLog.Success;
            }

            return TipoLog.Information;
        }

        private IEnumerable<Notification> VerificarValidacao(IEnumerable<Notification> notifications)
        {
            return notifications.Where(notification => notification.IsValidate).ToArray();
        }
    }
}
