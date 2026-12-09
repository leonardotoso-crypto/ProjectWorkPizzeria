using Microsoft.EntityFrameworkCore;
using OneOf;
using ProjectWorkPizzeria.Core.Application.Ingrediente.Dtos;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;

namespace ProjectWorkPizzeria.Core.Application.Ingrediente.Queries;

public class ListIngredientiDaRimuovereQuery : IRequest<OneOf<List<IngredienteDaRimuovereDto>, NotFoundResult>>
{
    public int ArticoloId { get; set; }
    public TipoIngrediente Tipo { get; set; }

    public class Handler : IRequestHandler<ListIngredientiDaRimuovereQuery, OneOf<List<IngredienteDaRimuovereDto>, NotFoundResult>>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<OneOf<List<IngredienteDaRimuovereDto>, NotFoundResult>> Handle(ListIngredientiDaRimuovereQuery request, CancellationToken ct)
        {
            var articolo = await _context.Articoli
                .FirstOrDefaultAsync(a => a.Id == request.ArticoloId, ct);

            if (articolo == null)
            {
                return new NotFoundResult("articolo.notFound");
            }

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

