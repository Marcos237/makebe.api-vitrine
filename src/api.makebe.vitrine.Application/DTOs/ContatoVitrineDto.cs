namespace api.makebe.vitrine.Application.DTOs;

public sealed class ContatoVitrineDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}
