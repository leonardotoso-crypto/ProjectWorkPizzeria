using Microsoft.EntityFrameworkCore;
using OneOf;
using ProjectWorkPizzeria.Core.Application.Articolo.Dtos;
using ProjectWorkPizzeria.Core.Application.Articolo.Queries;
using ProjectWorkPizzeria.Core.Application.Ingrediente.Dtos;
using ProjectWorkPizzeria.Core.Application.Ingrediente.Queries;
using ProjectWorkPizzeria.Core.Application.Ordine.Commands;
using ProjectWorkPizzeria.Core.Application.Ordine.Dtos;
using ProjectWorkPizzeria.Core.Application.Ordine.Queries;
using ProjectWorkPizzeria.Core.Application.RigaOrdine.Commands;
using ProjectWorkPizzeria.Core.Application.RigaOrdine.Dtos;
using ProjectWorkPizzeria.Core.Application.Tavolo.Dtos;
using ProjectWorkPizzeria.Core.Application.Tavolo.Queries;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Common.Results;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// 1. Controller
builder.Services.AddControllers();

// 2. Database (sostituisci MainContext con il nome della tua classe che implementa IMainContext)
builder.Services.AddDbContext<IMainContext, MainContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Registrazione Handler (Tavoli, Articoli, Ingredienti, Ordini, RigheOrdine)
builder.Services.AddScoped<IRequestHandler<ListTavoliQuery, List<TavoloDto>>, ListTavoliQuery.Handler>();
builder.Services.AddScoped<IRequestHandler<ListPizzeQuery, List<ArticoloDto>>, ListPizzeQuery.Handler>();
builder.Services.AddScoped<IRequestHandler<ListBevandeQuery, List<ArticoloDto>>, ListBevandeQuery.Handler>();
builder.Services.AddScoped<IRequestHandler<ListIngredientiAggiuntiviQuery, List<IngredienteAggiuntivoDto>>, ListIngredientiAggiuntiviQuery.Handler>();
builder.Services.AddScoped<IRequestHandler<ListIngredientiDaRimuovereQuery, OneOf<List<IngredienteDaRimuovereDto>, NotFoundResult>>, ListIngredientiDaRimuovereQuery.Handler>();

builder.Services.AddScoped<IRequestHandler<CreateOrdineCommand, OneOf<int, NotFoundResult, InvalidResult>>, CreateOrdineCommand.Handler>();
builder.Services.AddScoped<IRequestHandler<ChangeOrdineStatoCommand, OneOf<bool, NotFoundResult, InvalidResult>>, ChangeOrdineStatoCommand.Handler>();
builder.Services.AddScoped<IRequestHandler<GetOrdineQuery, OneOf<OrdineDto, NotFoundResult, InvalidResult>>, GetOrdineQuery.Handler>();
builder.Services.AddScoped<IRequestHandler<ListOrdiniCucinaQuery, List<OrdineCucinaDto>>, ListOrdiniCucinaQuery.Handler>();
builder.Services.AddScoped<IRequestHandler<SetOrdineProntoPerCucinaCommand, OneOf<bool, NotFoundResult, InvalidResult>>,SetOrdineProntoPerCucinaCommand.Handler>();

builder.Services.AddScoped<IRequestHandler<AddRigheOrdineCommand, OneOf<bool, NotFoundResult, InvalidResult, NoContentResult>>, AddRigheOrdineCommand.Handler>();
builder.Services.AddScoped<IRequestHandler<AddRigaOrdineChangeCommand, OneOf<RicalcoloTotaleDto, NotFoundResult, InvalidResult>>, AddRigaOrdineChangeCommand.Handler>();
builder.Services.AddScoped<IRequestHandler<DeleteRigaOrdineCommand, OneOf<NoContentResult, NotFoundResult, InvalidResult>>, DeleteRigaOrdineCommand.Handler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();