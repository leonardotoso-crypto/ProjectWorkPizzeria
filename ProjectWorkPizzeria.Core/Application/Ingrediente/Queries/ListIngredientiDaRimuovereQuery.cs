using ProjectWorkPizzeria.Core.Application.Ingrediente.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ProjectWorkPizzeria.Core.Application.Ingrediente.Queries;

public class ListIngredientiDaRimuovereQuery : IRequest<List<IngredienteDaRimuovereDto>>
{
    public int ArticoloId { get; set; }
    public TipoIngrediente Tipo { get; set; }

    public class Handler : IRequestHandler<ListIngredientiDaRimuovereQuery, List<IngredienteDaRimuovereDto>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<List<IngredienteDaRimuovereDto>> Handle(ListIngredientiDaRimuovereQuery request, CancellationToken ct)
        {
            return await _context.ArticoloIngredienti
                .Where(a => a.Articolo_Id == request.ArticoloId && a.Ingrediente.Tipo == request.Tipo.ToString())
                .OrderBy(a => a.Ingrediente.Nome)
                .Select(a => new IngredienteDaRimuovereDto(
                    a.Ingrediente.Id,
                    a.Ingrediente.Nome
                    ))
                .ToListAsync(ct);
        }
    }
}

