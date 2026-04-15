using Microsoft.AspNetCore.Mvc;
using MinhasReceitas.Model;
using MinhasReceitas.Repository;

[ApiController]
[Route("api/[controller]")]
public class ReceitasController : ControllerBase
{
    private static List<Receita> receitas = ReceitaRepository.Receitas;

    /// <summary>
    /// Retorna todas as receitas cadastradas.
    /// </summary>
    /// <returns>Lista de receitas.</returns>
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(receitas);
    }

    /// <summary>
    /// Retorna uma receita específica pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador da receita.</param>
    /// <returns>Receita encontrada ou NotFound se não existir.</returns>
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var receita = receitas.FirstOrDefault(r => r.Id == id);
        return receita is null ? NotFound() : Ok(receita);
    }

    /// <summary>
    /// Cria uma nova receita.
    /// </summary>
    /// <param name="receita">Objeto receita enviado no corpo da requisição.</param>
    /// <returns>Receita criada com status 201.</returns>
    [HttpPost]
    public IActionResult Create([FromBody] Receita receita)
    {
        if (receita.Ingredientes is null)
            throw new Exception("Lista de ingredientes não pode ser nula");

        receita.Id = receitas.Any() ? receitas.Max(r => r.Id) + 1 : 1;
        receitas.Add(receita);

        return Created($"/api/receitas/{receita.Id}", receita);
    }

    /// <summary>
    /// Atualiza os ingredientes de uma receita existente.
    /// </summary>
    /// <param name="id">Identificador da receita.</param>
    /// <param name="ingredientes">Lista de ingredientes atualizada.</param>
    /// <returns>Receita atualizada ou NotFound se não existir.</returns>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] List<string> ingredientes)
    {
        if (ingredientes is null)
            throw new Exception("Ingredientes inválidos");

        var receita = receitas.FirstOrDefault(r => r.Id == id);
        if (receita is null)
            return NotFound();

        receita.Ingredientes = ingredientes;
        return Ok(receita);
    }

    /// <summary>
    /// Remove uma receita pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador da receita.</param>
    /// <returns>Status 204 se removida ou NotFound se não existir.</returns>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var receita = receitas.FirstOrDefault(r => r.Id == id);
        if (receita is null)
            return NotFound();

        receitas.Remove(receita);
        return NoContent();
    }

    /// <summary>
    /// Retorna todas as receitas que possuem a tag informada.
    /// </summary>
    /// <param name="slug">Tag associada à receita.</param>
    /// <returns>Lista de receitas filtradas pela tag.</returns>
    [HttpGet("tag/{slug:alpha}")]
    public IActionResult GetByTag(string slug)
    {
        var resultado = receitas
            .Where(r => r.Tag.Equals(slug, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(resultado);
    }
}
