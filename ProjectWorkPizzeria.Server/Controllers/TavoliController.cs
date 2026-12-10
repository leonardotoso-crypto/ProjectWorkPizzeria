using Microsoft.AspNetCore.Mvc;
using ProjectWorkPizzeria.Core.Application.Tavolo.Dtos;
using ProjectWorkPizzeria.Core.Application.Tavolo.Queries;
using ProjectWorkPizzeria.Core.Common;

namespace ProjectWorkPizzeria.Server.Controllers;

public class TavoliController : OneOfController
{
    /// Ritorna la lista di tutti i tavoli ordinata per numero di tavolo
    [HttpGet("tavoli")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<TavoloDto>))]
    public async Task<ActionResult<List<TavoloDto>>> ListTavoli(
        [FromServices] IRequestHandler<ListTavoliQuery, List<TavoloDto>> handler,
        CancellationToken ct = default)
    {
        var result = await handler.Handle(new ListTavoliQuery(), ct);
        return Ok(result);
    }
}