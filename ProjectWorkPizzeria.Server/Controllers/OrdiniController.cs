using Microsoft.AspNetCore.Mvc;
using OneOf;
using ProjectWorkPizzeria.Core.Application.Ordine.Commands;
using ProjectWorkPizzeria.Core.Application.Ordine.Dtos;
using ProjectWorkPizzeria.Core.Application.Ordine.Queries;
using ProjectWorkPizzeria.Core.Common;

namespace ProjectWorkPizzeria.Server.Controllers;

public class OrdiniController : OneOfController
{
    /// Body: { "numOspiti": 4 }. L'Id del Tavolo arriva dal percorso.
    /// Torna 404 quando il Tavolo non esiste, 400 quando il Tavolo è già occupato oppure il numero di Ospiti inserito è minore di 1.
    [HttpPost("tavoli/{id:int}/ordini")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(int))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> CreateOrdine(
        int id,
        [FromBody] CreateOrdineCommand command,
        [FromServices] IRequestHandler<CreateOrdineCommand, OneOf<int, Core.Common.Results.NotFoundResult, Core.Common.Results.InvalidResult>> handler,
        CancellationToken ct = default)
    {
        command.TavoloId = id;
        var result = await handler.Handle(command, ct);
        return Match(result, ordineId => Ok(ordineId));
    }

    /// Body: { "newStato": 1 } (enum come numero). L'Id dell'Ordine arriva dal percorso.
    /// risponde 404 quando l'Ordine non esiste, 400 quando lo Stato non è valido.
    [HttpPut("ordini/{id:int}/stato")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ChangeStato(
        int id,
        [FromBody] ChangeOrdineStatoCommand command,
        [FromServices] IRequestHandler<ChangeOrdineStatoCommand, OneOf<bool, Core.Common.Results.NotFoundResult, Core.Common.Results.InvalidResult>> handler,
        CancellationToken ct = default)
    {
        command.OrdineId = id;
        var result = await handler.Handle(command, ct);
        return Match(result, success => Ok(success));
    }
    
    /// Prende l'Ordine aperto del Tavolo con l'Id nel percorso.
    /// Torna 404 quando il Tavolo o un suo Ordine in stato "Aperto" non esiste, 400 quando il tavolo è libero.
    [HttpGet("tavoli/{id:int}/ordine")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrdineDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetOrdine(
        int id,
        [FromServices] IRequestHandler<GetOrdineQuery, OneOf<OrdineDto, Core.Common.Results.NotFoundResult, Core.Common.Results.InvalidResult>> handler,
        CancellationToken ct = default)
    {
        var query = new GetOrdineQuery { TavoloId = id };
        var result = await handler.Handle(query, ct);
        return Match(result, item => Ok(item));
    }

    /// Torna tutti gli Ordini con stato "Aperto" con i suoi articoli per mostrarli alla cucina.
    [HttpGet("ordini/cucina")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<OrdineCucinaDto>))]
    public async Task<ActionResult<List<OrdineCucinaDto>>> ListOrdiniCucina(
        [FromServices] IRequestHandler<ListOrdiniCucinaQuery, List<OrdineCucinaDto>> handler,
        CancellationToken ct = default)
    {
        var result = await handler.Handle(new ListOrdiniCucinaQuery(), ct);
        return Ok(result);
    }

    /// Imposta l'Ordine con l'Id nel percorso come pronto per la cucina (Pronto_Per_Cucina = true).
    /// Risponde 404 quando l'Ordine non esiste, 400 in caso di richiesta non valida.
    [HttpPut("ordini/{id:int}/pronto-per-cucina")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> SetProntoPerCucina(
        int id,
        [FromServices] IRequestHandler<SetOrdineProntoPerCucinaCommand, OneOf<bool, Core.Common.Results.NotFoundResult, Core.Common.Results.InvalidResult>> handler,
        CancellationToken ct = default)
    {
        var command = new SetOrdineProntoPerCucinaCommand { OrdineId = id };
        var result = await handler.Handle(command, ct);
        return Match(result, success => Ok(success));
    }
}