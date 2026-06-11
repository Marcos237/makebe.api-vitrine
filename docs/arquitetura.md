# Estrutura do Projeto

## Arquitetura

O projeto segue uma arquitetura em camadas baseada em princípios de Clean Architecture e separação de responsabilidades.

## Estrutura das Camadas

```text
src/
│
├── WebApi
├── Application
├── CrossCutting.Shared
├── DependencyInjection
├── Domain
└── Infrastructure
```

---

# Camadas

## WebApi

Responsável pela exposição dos endpoints HTTP da aplicação.

### Responsabilidades

- Controllers
- Configuração da API
- Middlewares
- Autenticação/JWT
- Swagger
- Filtros
- Entrada e saída HTTP

### Dependências

```text
Application
DependencyInjection
CrossCutting.Shared
```

---

## Application

Responsável pelas regras de aplicação e orquestração dos casos de uso.

### Responsabilidades

- Services
- DTOs
- Interfaces
- Casos de uso
- Validações
- Mapeamentos

### Dependências

```text
Domain
CrossCutting.Shared
```

---

## Domain

Camada central da aplicação.

### Responsabilidades

- Entidades
- Regras de negócio
- Interfaces de repositório
- Value Objects
- Enums
- Aggregates

### Regras

- Não deve depender de nenhuma outra camada.
- Deve conter apenas regras de negócio.

---

## Infrastructure

Responsável pelo acesso a dados e integrações externas.

### Responsabilidades

- Repositórios
- Entity Framework / Dapper
- Integrações externas
- Serviços de infraestrutura
- Contextos de banco

### Dependências

```text
Domain
CrossCutting.Shared
```

---

## DependencyInjection

Centraliza toda configuração de injeção de dependência.

### Responsabilidades

- Registro de serviços
- Registro de repositórios
- Configuração de interfaces
- Configuração de providers

### Dependências

```text
Application
Infrastructure
```

---

## CrossCutting.Shared

Biblioteca compartilhada entre as camadas.

### Responsabilidades

- Helpers
- Extensions
- Exceptions
- Responses padrão
- Utilitários
- Constantes

---

# Fluxo da Aplicação

```text
WebApi
   ↓
Application
   ↓
Domain
   ↓
Infrastructure
```

---

# Padrões Utilizados

- Clean Architecture
- SOLID
- Dependency Injection
- Repository Pattern
- Service Pattern

---

# Objetivos da Arquitetura

- Baixo acoplamento
- Alta coesão
- Facilidade de testes
- Escalabilidade
- Organização do domínio
- Separação de responsabilidades
