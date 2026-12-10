using Microsoft.AspNetCore.Mvc;
using OneOf;
using ProjectWorkPizzeria.Core.Application.RigaOrdine.Commands;
using ProjectWorkPizzeria.Core.Application.RigaOrdine.Dtos;
using ProjectWorkPizzeria.Core.Common;

namespace ProjectWorkPizzeria.Server.Controllers;

public class RigheOrdineController : OneOfController
{
    /// Body: { "articoliId": [1, 2, 3] }, l'id dell'ordine arriva dal percorso
    /// Torna 204 quando ArticoliId è vuoto, 404 quando l'Ordine o anche solo uno degli Articoli non esiste, 400 quando lo Stato non è valido.
    [HttpPost("ordini/{id:int}/righe")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> AddRigheOrdine(
        int id,
        [FromBody] AddRigheOrdineCommand command,
        [FromServices] IRequestHandler<AddRigheOrdineCommand, OneOf<bool, Core.Common.Results.NotFoundResult, Core.Common.Results.InvalidResult, Core.Common.Results.NoContentResult>> handler,
        CancellationToken ct = default)
    {
        command.OrdineId = id;
        var result = await handler.Handle(command, ct);
        return Match(result, success => Ok(success));
    }

    /// Body: { "nota": "Ben cotta", "modifiche": [{ "id": 1, "tipo": "Aggiunta" }] }. L'Id della Riga ordine arriva dal percorso. 
    /// Torna 404 quando la Riga, l'Ordine o gli Ingredienti non esistono, 400 quando lo Stato della Riga non è valido.
    [HttpPut("righe-ordine/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RicalcoloTotaleDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> AddRigaOrdineChange(
        int id,
        [FromBody] AddRigaOrdineChangeCommand command,
        [FromServices] IRequestHandler<AddRigaOrdineChangeCommand, OneOf<RicalcoloTotaleDto, Core.Common.Results.NotFoundResult, Core.Common.Results.InvalidResult>> handler,
        CancellationToken ct = default)
    {
        command.RigaOrdineId = id;
        var result = await handler.Handle(command, ct);
        return Match(result, item => Ok(item));
    }

    /// Elimina una Riga ordine di un ordine aperto, il suo Id viene dal percorso.
    /// Torna 204 se è stata eliminata con successo, 404 quando la Riga non esiste, 400 quando lo Stato della Riga non è valido.
    [HttpDelete("righe-ordine/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> DeleteRigaOrdine(
        int id,
        [FromServices] IRequestHandler<DeleteRigaOrdineCommand, OneOf<Core.Common.Results.NoContentResult, Core.Common.Results.NotFoundResult, Core.Common.Results.InvalidResult>> handler,
        CancellationToken ct = default)
    {
        var command = new DeleteRigaOrdineCommand { RigaOrdineId = id };
        var result = await handler.Handle(command, ct);
        return Match(result, _ => NoContent());
    }
}