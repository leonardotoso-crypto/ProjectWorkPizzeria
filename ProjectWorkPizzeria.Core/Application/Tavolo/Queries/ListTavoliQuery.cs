using Microsoft.EntityFrameworkCore;
using ProjectWorkPizzeria.Core.Application.Tavolo.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.Tavolo.Queries;

public class ListTavoliQuery : IRequest<List<TavoloDto>>
{
    public class Handler : IRequestHandler<ListTavoliQuery, List<TavoloDto>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<List<TavoloDto>> Handle (ListTavoliQuery request, CancellationToken ct)
        {
            return await _context.Tavoli
                .OrderBy(t => t.Numero)
                .Select(t => new TavoloDto(
                    t.Id,
                    t.Numero,
                    t.Posti,
                    t.Stato,
                    t.Ordini
                        .Where(o => o.Stato == StatoOrdine.Aperto.ToString() || o.Stato == StatoOrdine.Completato.ToString())
                        .Select(o => o.Coperti)
                        .FirstOrDefault()
                    ))
                .ToListAsync(ct);
        }
    }
}
