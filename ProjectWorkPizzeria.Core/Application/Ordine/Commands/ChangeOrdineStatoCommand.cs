using Microsoft.EntityFrameworkCore;
using OneOf;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Commands;

public class ChangeOrdineStatoCommand : IRequest<OneOf<bool, NotFoundResult, InvalidResult>>
{
    public int OrdineId { get; set; }
    public StatoOrdine NewStato { get; set; }

    public class Handler : IRequestHandler<ChangeOrdineStatoCommand, OneOf<bool, NotFoundResult, InvalidResult>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OneOf<bool, NotFoundResult, InvalidResult>> Handle(ChangeOrdineStatoCommand request, CancellationToken ct)
        {
            var ordine = await _context.Ordini
                .Include(t => t.RigheOrdine)
                .FirstOrDefaultAsync(t => t.Id == request.OrdineId, ct);

            if (ordine == null)
            {
                return new NotFoundResult("ordine.notFound");
            }

            if (!Enum.IsDefined(request.NewStato) || 
                ordine.Stato == StatoOrdine.Annullato.ToString() || 
                ordine.Stato == StatoOrdine.Pagato.ToString())
            {
                return new InvalidResult("NewStato", "Stato non valido.");
            }

            ordine.Stato = request.NewStato.ToString();

            if (request.NewStato == StatoOrdine.Pagato || request.NewStato == StatoOrdine.Annullato)
            {
                ordine.Data_Ora_Chiusura = DateTime.Now;
            }

            foreach (var riga in ordine.RigheOrdine)
            {
                riga.Stato = request.NewStato.ToString();
            }

            await _context.SaveChangesAsync(ct);

            return true;
        }
    }
}
