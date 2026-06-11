namespace api.makebe.vitrine.Application.DTOs;

public sealed class PeriodoDisponivelAgendamentoRequestDto
{
    public int CodigoServico { get; init; }
    public int CodigoColaboradorId { get; init; }
    public DateTime DataEscolhida { get; init; }
}
