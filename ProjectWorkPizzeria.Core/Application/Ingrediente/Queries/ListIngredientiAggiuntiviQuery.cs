using ProjectWorkPizzeria.Core.Application.Ingrediente.Dtos;
using ProjectWorkPizzeria.Core.Application.Articolo.Queries;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ProjectWorkPizzeria.Core.Application.Ingrediente.Queries;

public class ListIngredientiAggiuntiviQuery : IRequest<List<IngredienteAggiuntivoDto>>
{
    public TipoIngrediente Tipo { get; set; }

    public class Handler : IRequestHandler<ListIngredientiAggiuntiviQuery, List<IngredienteAggiuntivoDto>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<List<IngredienteAggiuntivoDto>> Handle(ListIngredientiAggiuntiviQuery request, CancellationToken ct)
        {
            return await _context.Ingredienti
                .Where(a => a.Tipo == request.Tipo.ToString())
                .OrderBy(a => a.Nome)
                .Select(t => new IngredienteAggiuntivoDto(
                    t.Id,
                    t.Nome,
                    t.Costo_Aggiunta
                    ))
                .ToListAsync(ct);
        }
    }
}

