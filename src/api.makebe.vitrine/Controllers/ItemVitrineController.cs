using api.makebe.vitrine.Application.DTOs;
using api.makebe.vitrine.Application.Interfaces;
using api.makebe.vitrine.CrossCutting.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace api.makebe.vitrine.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ItemVitrineController : ControllerBase
{
    private readonly IItemVitrineAppService _itemVitrineAppService;

    public ItemVitrineController(IItemVitrineAppService itemVitrineAppService)
    {
        _itemVitrineAppService = itemVitrineAppService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<ItemVitrineDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var items = await _itemVitrineAppService.GetAllActiveAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<ItemVitrineDto>>.Ok(items, null, ""));
    }
}
