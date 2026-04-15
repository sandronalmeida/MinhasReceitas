using MinhasReceitas.Filtros;
using MinhasReceitas.Middleware;
using MinhasReceitas.Model;
using System.Text.Json.Serialization;

/// <summary>
/// Classe principal da aplicação MinhasReceitas.
/// Configura serviços, middlewares e endpoints da API.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

/// <summary>
/// Configura os Controllers da aplicação.
/// Adiciona o filtro EnvelopeResultFilter e define opções de serialização JSON.
/// </summary>
builder.Services.AddControllers(options =>
{
    options.Filters.Add<EnvelopeResultFilter>();
})
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
    });

// Configura o JSON para Minimal APIs
//builder.Services.ConfigureHttpJsonOptions(options =>
//{
//   options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
//});

/// <summary>
/// Cria a aplicação a partir das configurações.
/// </summary>
var app = builder.Build();

/// <summary>
/// Middleware responsável por tratamento global de erros.
/// </summary>
app.UseMiddleware<ErrorHandlingMiddleware>();

/// <summary>
/// Middleware responsável por controle de acessos e logging.
/// </summary>
app.UseMiddleware<ControleAcessosMiddleware>();

/// <summary>
/// Mapeia os Controllers para responder às rotas configuradas.
/// </summary>
app.MapControllers();

//// carrega as receitas
//var receitas = ReceitaRepository.Receitas;

//// Endpoints
//app.MapGet("/api/receitas", () =>
//{
//    return Results.Ok(receitas);
//});

//app.MapGet("/api/receitas/{id:int}", (int id) =>
//{
//    var receita = receitas.FirstOrDefault(r => r.Id == id);

//    return receita is null
//        ? Results.NotFound()
//        : Results.Ok(receita);
//});


//app.MapPost("/api/receitas", (Receita receita) =>
//{
//    if (receita.Ingredientes is null)
//        throw new Exception("Lista de ingredientes não pode ser nula");

//    receita.Id = receitas.Any() ? receitas.Max(r => r.Id) + 1 : 1;
//    receitas.Add(receita);

//    return Results.Created($"/api/receitas/{receita.Id}", receita);
//});


//app.MapPut("/api/receitas/{id:int}", (int id, List<string> ingredientes) =>
//{
//    if (ingredientes is null)
//        throw new Exception("Ingredientes inválidos");

//    var receita = receitas.FirstOrDefault(r => r.Id == id);

//    if (receita is null)
//        return Results.NotFound();

//    receita.Ingredientes = ingredientes;

//    return Results.Ok(receita);
//});


//app.MapDelete("/api/receitas/{id:int}", (int id) =>
//{
//    var receita = receitas.FirstOrDefault(r => r.Id == id);

//    if (receita is null)
//        return Results.NotFound();

//    receitas.Remove(receita);

//    return Results.NoContent();
//});


//app.MapGet("/api/receitas/tag/{slug:alpha}", (string slug) =>
//{
//    var resultado = receitas
//        .Where(r => r.Tag.Equals(slug, StringComparison.OrdinalIgnoreCase))
//        .ToList();

//    return Results.Ok(resultado);
//});

/// <summary>
/// Executa a aplicação.
/// </summary>
app.Run();

/// <summary>
/// Contexto de serialização JSON gerado por Source Generator.
/// Define os tipos que terão suporte de serialização.
/// </summary>
[JsonSerializable(typeof(EnvelopeResponse<object>))]
[JsonSerializable(typeof(EnvelopeError))]

[JsonSerializable(typeof(List<Receita>))]
[JsonSerializable(typeof(Receita))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}
