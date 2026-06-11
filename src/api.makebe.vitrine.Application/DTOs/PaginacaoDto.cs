namespace api.makebe.vitrine.Application.DTOs;

public sealed class PaginacaoDto<T> where T : class
{
    public int QuantidadePagina { get; set; } = 10;
    public int TotalPaginas { get; set; } = 1;
    public int Total { get; set; }
    public int PaginaAtual { get; set; } = 1;
    public int RegistroInicial { get; set; } = 1;
    public IEnumerable<T> Objetos { get; set; } = Enumerable.Empty<T>();
}
