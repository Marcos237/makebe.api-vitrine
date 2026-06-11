namespace api.makebe.vitrine.Domain.Entities;

public sealed class LojaVitrine
{
    public LojaVitrine(Guid id, string codigo, string nome, bool ativa, DateTime dataEvento, string tipoEvento)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("The store id must be informed.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("The store code must be informed.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("The store name must be informed.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(tipoEvento))
        {
            throw new ArgumentException("The event type must be informed.", nameof(tipoEvento));
        }

        Id = id;
        Codigo = codigo.Trim();
        Nome = nome.Trim();
        Ativa = ativa;
        DataEvento = dataEvento;
        TipoEvento = tipoEvento.Trim();
    }

    public Guid Id { get; }
    public string Codigo { get; }
    public string Nome { get; }
    public bool Ativa { get; }
    public DateTime DataEvento { get; }
    public string TipoEvento { get; }
}
