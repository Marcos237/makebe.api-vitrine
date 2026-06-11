namespace api.makebe.vitrine.Application.DTOs;

public sealed class ServicosVitrineDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Subtitulo { get; set; }
    public string? Texto { get; set; }
    public string? Categoria { get; set; }
    public string? UrlImagem { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Status { get; set; }
}
