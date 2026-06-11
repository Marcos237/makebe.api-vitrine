# Implementação de Consumer MassTransit

## Objetivo

Esta aplicação será responsável por:

- Consumir eventos do RabbitMQ
- Processar mensagens publicadas por outra aplicação
- Persistir dados
- Disponibilizar endpoints HTTP para consulta/testes
- Seguir arquitetura DDD existente
- Utilizar MassTransit

---

# Arquitetura Obrigatória

A implementação deve seguir:

- DDD
- SOLID
- Clean Architecture
- Dependency Injection
- Async/Await
- Separação de responsabilidades

---

# Estrutura Esperada

Application/
Domain/
Infrastructure/
Infrastructure.Data/
Infrastructure.IoC/
WebApi/

---

# Responsabilidades das Camadas

## Domain

Responsável apenas por:

- Entities
- Interfaces
- Enums
- Regras de negócio

NUNCA colocar:

- Consumer
- RabbitMQ
- Controller
- DTO externo
- Código MassTransit

---

## Application

Responsável por:

- DTOs
- Services
- UseCases
- Interfaces
- Commands
- Queries

Toda regra de aplicação deve ficar aqui.

---

## Infrastructure

Responsável por:

- Consumers
- Configuração MassTransit
- Integrações
- Persistência
- Repositories

Estrutura esperada:

Infrastructure/
 └── Messaging/
      ├── Consumers/
      ├── Contracts/
      ├── Services/
      └── Configurations/

---

# Contrato do Evento

O contrato recebido deve conter:

```csharp
using api.makebe.agenda.infra.crosscutting.Entidades;
using MassTransit;

namespace LojasEvent
{
    [EntityName("lojas-vitrine-publicadas")]
    public class LojasVitrinePublicadasEvent : ILojasVitrinePublicadasEvent
    {
        public string Tipo { get; set; } = string.Empty;
        public IEnumerable<LojaVitrineEvent> Lojas { get; set; } = Enumerable.Empty<LojaVitrineEvent>();
        public DateTime DataEvento { get; set; } = DateTime.Now;
    }
}
