using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.applications.Filters.Authorization;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using lib.makebe.domain.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Authorize(Policy = "Bearer")]
[AuthorizationFilter(PapeisPermissoes.GerenciaPropriaContaCliente)]
[Route("vitrine")]
public sealed class ColaboradorAgendamentoController : BaseController
{
    private readonly IAgendamentoPersistenciaAppService _agendamentoPersistenciaAppService;
    private readonly IDesativarAgendamentoAppService _desativarAgendamentoAppService;
    private readonly IColaboradorAgendamentoAppService _colaboradorAgendamentoAppService;
    private readonly IMeusAgendamentosAppService _meusAgendamentosAppService;
    private readonly IPeriodoDisponivelAgendamentoAppService _periodoDisponivelAgendamentoAppService;

    public ColaboradorAgendamentoController(
        IAgendamentoPersistenciaAppService agendamentoPersistenciaAppService,
        IDesativarAgendamentoAppService desativarAgendamentoAppService,
        IColaboradorAgendamentoAppService colaboradorAgendamentoAppService,
        IMeusAgendamentosAppService meusAgendamentosAppService,
        IPeriodoDisponivelAgendamentoAppService periodoDisponivelAgendamentoAppService)
    {
        _agendamentoPersistenciaAppService = agendamentoPersistenciaAppService;
        _desativarAgendamentoAppService = desativarAgendamentoAppService;
        _colaboradorAgendamentoAppService = colaboradorAgendamentoAppService;
        _meusAgendamentosAppService = meusAgendamentosAppService;
        _periodoDisponivelAgendamentoAppService = periodoDisponivelAgendamentoAppService;
    }

    [HttpPost("colaborador-agendamento")]
    [ProducesResponseType(typeof(ApiResponse<AgendamentoDTO?>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<AgendamentoDTO?>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PersistirAsync([FromBody] AgendamentoPersistenciaRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            request.IdUsuario = Chave ?? string.Empty;
            var response = await _agendamentoPersistenciaAppService.PublishAgendamentoPersistenciaAsync(request, cancellationToken);

            return Accepted(ApiResponse<AgendamentoDTO?>.Ok(response.Agendamento, response.Notifications));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<AgendamentoDTO?>.Error(ex.Message));
        }
    }

    [HttpPost("colaborador-agendamento/desativar")]
    [ProducesResponseType(typeof(ApiResponse<DesativarAgendamentoDto>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<DesativarAgendamentoDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DesativarAsync([FromBody] DesativarAgendamentoRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _desativarAgendamentoAppService.PublishDesativarAgendamentoAsync(request, cancellationToken);

            return Accepted(ApiResponse<DesativarAgendamentoDto>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<DesativarAgendamentoDto>.Error(ex.Message));
        }
    }

    [HttpGet("colaborador-agendamento")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ColaboradorAgendamentoDto>>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ColaboradorAgendamentoDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PublishAsync(int colaboradorId, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _colaboradorAgendamentoAppService.PublishColaboradorAgendamentoAsync(
                new ColaboradorAgendamentoRequestDto { ColaboradorId = colaboradorId },
                cancellationToken);

            return Accepted(ApiResponse<IEnumerable<ColaboradorAgendamentoDto>>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<IEnumerable<ColaboradorAgendamentoDto>>.Error(ex.Message));
        }
    }

    [HttpGet("colaborador-agendamento/meus-agendamentos")]
    [ProducesResponseType(typeof(ApiResponse<PaginacaoDto<MeuAgendamentoDto>>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<PaginacaoDto<MeuAgendamentoDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PublishMeusAgendamentosAsync(int paginaAtual = 1, int quantidadePagina = 5, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _meusAgendamentosAppService.PublishMeusAgendamentosAsync(
                new MeusAgendamentosRequestDto
                {
                    UsuarioId = Chave ?? string.Empty,
                    PaginaAtual = paginaAtual,
                    QuantidadePagina = quantidadePagina
                },
                cancellationToken);

            return Accepted(ApiResponse<PaginacaoDto<MeuAgendamentoDto>>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<PaginacaoDto<MeuAgendamentoDto>>.Error(ex.Message));
        }
    }

    [HttpGet("colaborador-agendamento/periodos-disponiveis")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PeriodoDisponivelAgendamentoDto>>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PeriodoDisponivelAgendamentoDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> BuscarPeriodosDisponiveisAsync(int codigoServico, DateTime dataEscolhida, int codigoColaboradorId, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _periodoDisponivelAgendamentoAppService.PublishPeriodoDisponivelAgendamentoAsync(
                new PeriodoDisponivelAgendamentoRequestDto
                {
                    CodigoServico = codigoServico,
                    CodigoColaboradorId = codigoColaboradorId,
                    DataEscolhida = dataEscolhida
                },
                cancellationToken);

            return Accepted(ApiResponse<IEnumerable<PeriodoDisponivelAgendamentoDto>>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<IEnumerable<PeriodoDisponivelAgendamentoDto>>.Error(ex.Message));
        }
    }
}
