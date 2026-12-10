using Microsoft.EntityFrameworkCore;
using OneOf;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Commands;

public class CreateOrdineCommand : IRequest<OneOf<int, NotFoundResult, InvalidResult>>
{
    public int TavoloId { get; set; }
    public int NumOspiti { get; set; }

    public class Handler : IRequestHandler<CreateOrdineCommand, OneOf<int, NotFoundResult, InvalidResult>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OneOf<int, NotFoundResult, InvalidResult>> Handle(CreateOrdineCommand request, CancellationToken ct)
        {
            var tavolo = await _context.Tavoli
                .FirstOrDefaultAsync(t => t.Id == request.TavoloId, ct);

            if (tavolo == null)
            {
                return new NotFoundResult("tavolo.notFound");
            }

            if (tavolo.Stato == StatoTavolo.Occupato.ToString())
            {
                return new InvalidResult("StatoTavolo", "Stato non valido.");
            }

            if (request.NumOspiti < 1)
            {
                return new InvalidResult("NumeroOspiti", "Numero non valido.");
            }

            var ordine = new Entities.Ordine
            {
                Tavolo_Id = request.TavoloId,
                Coperti = request.NumOspiti,
                Data_Ora_Apertura = DateTime.Now,
                Stato = StatoOrdine.Aperto.ToString(),
                Totale = 0.00M,
                Pronto_Per_Cucina = false
            };

            _context.Ordini.Add(ordine);

            tavolo.Stato = StatoTavolo.Occupato.ToString();
            await _context.SaveChangesAsync(ct);

            return ordine.Id;
        }
    }
}
