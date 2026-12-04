using Microsoft.EntityFrameworkCore;
using ProjectWorkPizzeria.Core.Application.Tavolo.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;

namespace ProjectWorkPizzeria.Core.Application.Tavolo.Queries;

public class ListTablesQuery : IRequest<List<TavoloDto>>
{
    public class Handler : IRequestHandler<ListTablesQuery, List<TavoloDto>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<List<TavoloDto>> Handle (ListTablesQuery request, CancellationToken ct)
        {
            return await _context.Tavoli
                .OrderBy(t => t.Numero)
                .Select(t => new TavoloDto(
                    t.Id,
                    t.Numero,
                    t.Posti,
                    t.Stato
                    ))
                .ToListAsync(ct);
        }
    }
}
