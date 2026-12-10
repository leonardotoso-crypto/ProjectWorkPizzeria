using Microsoft.EntityFrameworkCore;
using OneOf;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.RigaOrdine.Commands;

public class DeleteRigaOrdineCommand : IRequest<OneOf<NoContentResult, NotFoundResult, InvalidResult>>
{
    public int RigaOrdineId { get; set; }

    public class Handler : IRequestHandler<DeleteRigaOrdineCommand, OneOf<NoContentResult, NotFoundResult, InvalidResult>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OneOf<NoContentResult, NotFoundResult, InvalidResult>> Handle(DeleteRigaOrdineCommand request, CancellationToken ct)
        {
            var rigaOrdine = await _context.RigheOrdine
                .FirstOrDefaultAsync(t => t.Id == request.RigaOrdineId, ct);

            if (rigaOrdine == null)
            {
                return new NotFoundResult("rigaOrdine.notFound");
            }

            if (rigaOrdine.Stato == StatoOrdine.Annullato.ToString() || rigaOrdine.Stato == StatoOrdine.Pagato.ToString() || rigaOrdine.Stato == StatoOrdine.Completato.ToString())
            {
                return new InvalidResult("RigaOrdineStato", "Stato non valido.");
            }

            _context.RigheOrdine.Remove(rigaOrdine);
            await _context.SaveChangesAsync(ct);

            return new NoContentResult("rigaOrdine.deleted");
        }
    }
}