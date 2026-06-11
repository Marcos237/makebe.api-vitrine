using Microsoft.AspNetCore.Http;

public static class JwtHelper
{
    public static string GetJwtToken(HttpContext httpContext)
    {
        string jwtToken = httpContext.Request.Headers["Authorization"].ToString() ?? string.Empty;
        string token = jwtToken.Replace("Bearer ", "");
        return token;
    }
}
