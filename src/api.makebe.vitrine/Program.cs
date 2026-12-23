using api.makebe.vitrine.CrossCutting.Shared.Helpers;
using api.makebe.vitrine.DependencyInjection;
using api.makebe.vitrine.domain.Notifications;
using Api.makebe.vitrine.Middleware;
using lib.makebe.Applications.IOC;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

ConfigHelper.Initialize(builder.Configuration);

builder.Services.InitializeApplicationsAutomapperBootstrapper();
builder.Services.InitializeLibDependencyInjection();

var chave = builder.Configuration["SysKey"] ?? string.Empty;
var key = Encoding.ASCII.GetBytes(chave);
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
var url = builder.Configuration["urlMakebe"] ?? "https://makebeapp.com.br";
var urlCompleta = builder.Configuration["urlMakebeCompleta"] ?? "https://www.makebeapp.com.br";

builder.Services.AddControllers(options =>
{
    options.Filters.Add<NotificationFilter>();
});
builder.Services.AddProjectDependencies(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<ApiSecurityOptions>(
    builder.Configuration.GetSection(ApiSecurityOptions.SectionName));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Bearer", new AuthorizationPolicyBuilder()
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .Build());
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionPolicy", policy =>
    {
        policy
            .WithOrigins(url, urlCompleta)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });

    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors("DevelopmentPolicy");
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseCors("ProductionPolicy");
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseMiddleware<ApiSecurityMiddleware>();
app.UseAuthentication();
app.UseMiddleware<LogResponseMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
