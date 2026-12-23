using api.makebe.vitrine.CrossCutting.Shared.Helpers;
using lib.makebe.applications.Security;
using lib.makebe.applications.Services.Interfaces;
using lib.makebe.domain.Enum;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;

namespace api.makebe.vitrine.applications.Filters.Authorization
{
    public class AuthorizationFilter : Attribute, IAsyncActionFilter
    {
        public PapeisPermissoes PapeisPermissoes { get; }
        public string? Chave { get; set; }

        public AuthorizationFilter(PapeisPermissoes papeisPermissoes)
        {
            PapeisPermissoes = papeisPermissoes;
            Chave = string.Empty;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var permissoesService = context.HttpContext.RequestServices.GetRequiredService<IPermissaoAutenticacaoService>();
            var token = JwtHelper.GetJwtToken(context.HttpContext);

            if (!TryValidateToken(token, out var claimsPrincipal))
            {
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
                return;
            }

            context.HttpContext.User = claimsPrincipal;

            if (!await IsAuthorized(permissoesService, PapeisPermissoes, claimsPrincipal.Identity!, token))
            {
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
                return;
            }

            await next();
        }

        private static bool TryValidateToken(string token, out ClaimsPrincipal claimsPrincipal)
        {
            claimsPrincipal = new ClaimsPrincipal();

            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            var secretKey = ConfigHelper.GetValue("SysKey");
            var jwtIssuer = ConfigHelper.GetValue("Jwt:Issuer");
            var jwtAudience = ConfigHelper.GetValue("Jwt:Audience");

            if (string.IsNullOrWhiteSpace(secretKey) ||
                string.IsNullOrWhiteSpace(jwtIssuer) ||
                string.IsNullOrWhiteSpace(jwtAudience))
            {
                return false;
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero
            };

            try
            {
                claimsPrincipal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

                return validatedToken is JwtSecurityToken jwtSecurityToken &&
                    jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static async Task<bool> IsAuthorized(
            IPermissaoAutenticacaoService permissoesService,
            PapeisPermissoes papeisPermissoes,
            IIdentity identity,
            string chave)
        {
            var claims = await IdentityExtensions.DecodificarJWT(identity);
            var papeisClaims = claims.Papeis ?? string.Empty;
            var usuarioId = claims.UsuarioId ?? string.Empty;

            var papeis = await permissoesService.ValidarPermissaoAutenticacao(papeisPermissoes, papeisClaims, usuarioId);
            return papeis.Any();
        }
    }
}
