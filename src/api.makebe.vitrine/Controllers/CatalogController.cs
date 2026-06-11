using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Helpers;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CatalogController : ControllerBase
{
    private readonly ICatalogAppService _catalogAppService;

    public CatalogController(ICatalogAppService catalogAppService)
    {
        _catalogAppService = catalogAppService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<CatalogItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var items = await _catalogAppService.GetCatalogAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<CatalogItemDto>>.Ok(items, null, ""));
    }
}
