namespace api.makebe.vitrine.Domain.Entities;

public sealed class ItemVitrine
{
    public int Id { get; set; }
    public int IdSessao { get; set; }
    public string? Titulo { get; set; }
    public string? Subtitulo { get; set; }
    public string? Texto { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Status { get; set; }
}
