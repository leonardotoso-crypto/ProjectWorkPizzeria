using Microsoft.AspNetCore.Mvc;
using ProjectWorkPizzeria.Core.Application.Articolo.Dtos;
using ProjectWorkPizzeria.Core.Application.Articolo.Queries;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Server.Controllers;

public class ArticoliController : OneOfController
{
    /// Restituisce la lista delle pizze filtrate per sottotipo (enum passato da query string o percorso).
    [HttpGet("articoli/pizze")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<ArticoloDto>))]
    public async Task<ActionResult<List<ArticoloDto>>> ListPizze(
        [FromQuery] SottotipoArticoloPizza sottotipo,
        [FromServices] IRequestHandler<ListPizzeQuery, List<ArticoloDto>> handler,
        CancellationToken ct = default)
    {
        var query = new ListPizzeQuery { Sottotipo = sottotipo };
        var result = await handler.Handle(query, ct);
        return Ok(result);
    }

    /// Restituisce la lista delle bevande filtrate per sottotipo (enum passato da query string o percorso).
    [HttpGet("articoli/bevande")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<ArticoloDto>))]
    public async Task<ActionResult<List<ArticoloDto>>> ListBevande(
        [FromQuery] SottotipoArticoloBevanda sottotipo,
        [FromServices] IRequestHandler<ListBevandeQuery, List<ArticoloDto>> handler,
        CancellationToken ct = default)
    {
        var query = new ListBevandeQuery { Sottotipo = sottotipo };
        var result = await handler.Handle(query, ct);
        return Ok(result);
    }
}