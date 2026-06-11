using api.makebe.vitrine.Domain.Entities;
using api.makebe.vitrine.Domain.Repositories;

namespace api.makebe.vitrine.Infrastructure.Repositories;

public sealed class InMemoryLojaVitrineRepository : ILojaVitrineRepository
{
    private static readonly List<LojaVitrine> _lojas = [];

    public Task UpsertRangeAsync(IEnumerable<LojaVitrine> lojas, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lojas);

        foreach (var loja in lojas)
        {
            var index = _lojas.FindIndex(x => x.Id == loja.Id);
            if (index >= 0)
            {
                _lojas[index] = loja;
            }
            else
            {
                _lojas.Add(loja);
            }
        }

        return Task.CompletedTask;
    }

    public Task<IEnumerable<LojaVitrine>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_lojas.AsEnumerable());

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_lojas.Count);
}
