Objetivo: Implementar o fluxo completo para buscar os contatos ativos da vitrine.

Entidade existente:

```csharp
namespace api.makebe.vitrine.Domain.Entities
{
    public class ContatoVitrine
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        public bool Ativo { get; set; }
    }
}
```

Consulta SQL:

```sql
SELECT
    Id,
    Titulo,
    Descricao
FROM ContatoVitrine
WHERE Ativo = 1
```

Implementar seguindo o padrão da solução:

1. Criar DTO de retorno contendo:

   * Id
   * Titulo
   * Descricao

2. Criar interface de repositório no domínio.

3. Criar implementação do repositório na camada Infrastructure utilizando Dapper.

4. Criar método assíncrono:

   ```csharp
   Task<List<ContatoVitrineDto>> ListarContatosAsync();
   ```

5. Criar serviço/aplicação responsável por consumir o repositório.

6. Criar interface do serviço.

7. Registrar todas as dependências no DI.

8. Criar controller REST:

   ```http
   GET /api/contato-vitrine
   ```

9. O endpoint deve retornar:

   ```json
   [
     {
       "id": 1,
       "titulo": "WhatsApp",
       "descricao": "(11) 99999-9999"
     }
   ]
   ```

10. Utilizar:

    * ASP.NET Core
    * Dapper
    * Injeção de Dependência
    * Async/Await
    * Repository Pattern

11. Seguir a estrutura de pastas já utilizada no projeto:

    * Domain
    * Infrastructure
    * Application
    * Api/Controllers

12. Gerar todos os arquivos completos:

    * DTO
    * Interface de Repositório
    * Repositório
    * Interface de Serviço
    * Serviço
    * Controller
    * Registro api.makebe.vitrine.DependencyInjection

13. Não gerar código fictício ou pseudocódigo. Entregar implementação completa e pronta para compilação.
