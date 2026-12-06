using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Commands;

public class ChangeOrdineStatoCommand : IRequest<bool>
{
    public int OrdineId { get; set; }
    public StatoOrdine NewStato { get; set; }

    public class Handler : IRequestHandler<ChangeOrdineStatoCommand, bool>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(ChangeOrdineStatoCommand request, CancellationToken ct)
        {
            var ordine = await _context.Ordini
                .FirstOrDefaultAsync(t => t.Id == request.OrdineId, ct);

            if (ordine == null)
            {
                // errore
            }

            if (!Enum.IsDefined(request.NewStato))
            {
                // errore
            }

            if (ordine.Stato == StatoOrdine.Annullato.ToString() || ordine.Stato == StatoOrdine.Pagato.ToString())
            {
                // errore
            }

            ordine.Stato = request.NewStato.ToString();

            await _context.SaveChangesAsync(ct);

            return true;
        }
    }
}
