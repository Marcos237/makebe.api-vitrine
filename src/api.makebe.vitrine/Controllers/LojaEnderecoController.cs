using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("vitrine")]
public sealed class LojaEnderecoController : ControllerBase
{
    private readonly ILojaEnderecoAppService _lojaEnderecoAppService;

    public LojaEnderecoController(ILojaEnderecoAppService lojaEnderecoAppService)
    {
        _lojaEnderecoAppService = lojaEnderecoAppService;
    }

    [HttpGet("loja-endereco")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LojaEnderecoDto>>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LojaEnderecoDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PublishAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _lojaEnderecoAppService.PublishLojasEnderecoAsync(
                new LojaEnderecoRequestDto { Id = id },
                cancellationToken);

            return Accepted(ApiResponse<IEnumerable<LojaEnderecoDto>>.Ok(response));
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(ApiResponse<IEnumerable<LojaEnderecoDto>>.Error(ex.Message));
        }
    }
}
