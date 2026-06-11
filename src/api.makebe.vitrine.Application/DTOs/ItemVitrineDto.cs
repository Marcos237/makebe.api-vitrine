namespace api.makebe.vitrine.Application.DTOs;

public sealed class ItemVitrineDto
{
    public int Id { get; set; }
    public int IdSessao { get; set; }
    public string? Titulo { get; set; }
    public string? Subtitulo { get; set; }
    public string? Texto { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Status { get; set; }
}
