namespace api.makebe.vitrine.Application.DTOs;

public sealed class ItemVitrinePesquisaDto
{
    public string? RazaoSocial { get; set; }
    public string? DescricaoCategoria { get; set; }
    public string? UrlImagem { get; set; }
    public int IdLoja { get; set; }
}
