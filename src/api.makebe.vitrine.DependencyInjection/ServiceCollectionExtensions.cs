using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.Application.Services;
using api.makebe.vitrine.domain.Notifications;
using api.makebe.vitrine.Domain.Repositories;
using api.makebe.vitrine.infra.crosscutting.Notifications.Interfaces;
using api.makebe.vitrine.Infrastructure.Messaging.Configurations;
using api.makebe.vitrine.Infrastructure.Messaging.Services;
using api.makebe.vitrine.Infrastructure.Repositories;
using api.makebesession.infra.crosscutting.infrastructure.Repository;
using Api.makebe.vitrine.Middleware;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace api.makebe.vitrine.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProjectDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ICatalogAppService, CatalogAppService>();
        services.AddScoped<IAgendamentoPersistenciaAppService, AgendamentoPersistenciaAppService>();
        services.AddScoped<IAgendamentoPersistenciaEventPublisher, AgendamentoPersistenciaEventPublisher>();
        services.AddScoped<IDesativarAgendamentoAppService, DesativarAgendamentoAppService>();
        services.AddScoped<IDesativarAgendamentoEventPublisher, DesativarAgendamentoEventPublisher>();
        services.AddScoped<IColaboradorAgendamentoAppService, ColaboradorAgendamentoAppService>();
        services.AddScoped<IColaboradorAgendamentoEventPublisher, ColaboradorAgendamentoEventPublisher>();
        services.AddScoped<IMeusAgendamentosAppService, MeusAgendamentosAppService>();
        services.AddScoped<IMeusAgendamentosEventPublisher, MeusAgendamentosEventPublisher>();
        services.AddScoped<IPeriodoDisponivelAgendamentoAppService, PeriodoDisponivelAgendamentoAppService>();
        services.AddScoped<IPeriodoDisponivelAgendamentoEventPublisher, PeriodoDisponivelAgendamentoEventPublisher>();
        services.AddScoped<IColaboradorPortifolioImagemAppService, ColaboradorPortifolioImagemAppService>();
        services.AddScoped<IColaboradorPortifolioImagemEventPublisher, ColaboradorPortifolioImagemEventPublisher>();
        services.AddScoped<IColaboradorProfissionalAppService, ColaboradorProfissionalAppService>();
        services.AddScoped<IColaboradorProfissionalEventPublisher, ColaboradorProfissionalEventPublisher>();
        services.AddScoped<IContatoVitrineAppService, ContatoVitrineAppService>();
        services.AddScoped<IItemVitrineAppService, ItemVitrineAppService>();
        services.AddScoped<IServicosVitrineAppService, ServicosVitrineAppService>();
        services.AddScoped<ILojaEnderecoAppService, LojaEnderecoAppService>();
        services.AddScoped<ILojaEnderecoEventPublisher, LojaEnderecoEventPublisher>();
        services.AddScoped<ILojaVitrineAppService, LojaVitrineAppService>();
        services.AddScoped<ILojaVitrineEventPublisher, LojaVitrineEventPublisher>();
        services.AddScoped<IPesquisaAgendamentoAppService, PesquisaAgendamentoAppService>();
        services.AddScoped<IPesquisarVitrineEventPublisher, PesquisarVitrineEventPublisher>();
        services.AddScoped<ILogRepository, LogRepository>();
        services.AddScoped<INotificationContext, NotificationContext>();
        services.AddScoped<NotificationFilter>();
        services.AddSingleton<ILojaVitrineConsumerHealthProvider, LojaVitrineConsumerHealthProvider>();
        services.AddScoped<ICatalogItemRepository, InMemoryCatalogItemRepository>();
        services.AddScoped<IContatoVitrineRepository, ContatoVitrineRepository>();
        services.AddScoped<IItemVitrineRepository, ItemVitrineRepository>();
        services.AddScoped<IServicosVitrineRepository, ServicosVitrineRepository>();
        services.AddScoped<ILojaVitrineRepository, InMemoryLojaVitrineRepository>();

        var rabbitMqSettings = RabbitMqSettings.FromConfiguration(configuration);

        services.AddSingleton<IOptions<RabbitMqSettings>>(Options.Create(rabbitMqSettings));

        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqSettings.Host, rabbitMqSettings.VirtualHost, h =>
                {
                    h.Username(rabbitMqSettings.Username);
                    h.Password(rabbitMqSettings.Password);
                });
            });
        });

        return services;
    }
}

