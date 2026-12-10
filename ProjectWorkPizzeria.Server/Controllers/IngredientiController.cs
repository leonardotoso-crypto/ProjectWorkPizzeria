using Microsoft.AspNetCore.Mvc;
using OneOf;
using ProjectWorkPizzeria.Core.Application.Ingrediente.Dtos;
using ProjectWorkPizzeria.Core.Application.Ingrediente.Queries;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Server.Controllers;

public class IngredientiController : OneOfController
{
    /// Restituisce la lista degli Ingredienti aggiuntivi filtrati per tipologia (enum passato da query string).
    [HttpGet("ingredienti/aggiuntivi")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<IngredienteAggiuntivoDto>))]
    public async Task<ActionResult<List<IngredienteAggiuntivoDto>>> ListIngredientiAggiuntivi(
        [FromQuery] TipoIngrediente tipo,
        [FromServices] IRequestHandler<ListIngredientiAggiuntiviQuery, List<IngredienteAggiuntivoDto>> handler,
        CancellationToken ct = default)
    {
        var query = new ListIngredientiAggiuntiviQuery { Tipo = tipo };
        var result = await handler.Handle(query, ct);
        return Ok(result);
    }

    /// Restituisce gli Ingredienti rimovibili di un Articolo specifico (id dal percorso) filtrati per tipologia (enum da query string).
    /// Torna 404 se l'Articolo non esiste.
    [HttpGet("articoli/{id:int}/ingredienti/da-rimuovere")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<IngredienteDaRimuovereDto>))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> ListIngredientiDaRimuovere(
        int id,
        [FromQuery] TipoIngrediente tipo,
        [FromServices] IRequestHandler<ListIngredientiDaRimuovereQuery, OneOf<List<IngredienteDaRimuovereDto>, Core.Common.Results.NotFoundResult>> handler,
        CancellationToken ct = default)
    {
        var query = new ListIngredientiDaRimuovereQuery
        {
            ArticoloId = id,
            Tipo = tipo
        };
        var result = await handler.Handle(query, ct);
        return Match(result, items => Ok(items));
    }
}