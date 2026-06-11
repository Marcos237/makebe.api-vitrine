using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ServicosVitrineController : ControllerBase
{
    private readonly IServicosVitrineAppService _servicosVitrineAppService;

    public ServicosVitrineController(IServicosVitrineAppService servicosVitrineAppService)
    {
        _servicosVitrineAppService = servicosVitrineAppService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<ServicosVitrineDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var items = await _servicosVitrineAppService.GetAllActiveAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<ServicosVitrineDto>>.Ok(items, null, ""));
    }
}
