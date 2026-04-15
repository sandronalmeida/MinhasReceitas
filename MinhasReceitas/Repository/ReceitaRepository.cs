    using MinhasReceitas.Model;

    namespace MinhasReceitas.Repository;

    /// <summary>
    /// Repositório estático que armazena receitas pré-definidas.
    /// Serve como fonte de dados em memória para a aplicação.
    /// </summary>
public static class ReceitaRepository
    {
    /// <summary>
    /// Lista de receitas disponíveis no repositório.
    /// Inicializada com alguns exemplos de receitas.
    /// </summary>
    public static List<Receita> Receitas { get; } = new()
    {
        new Receita
        {
            Id = 1,
            Nome = "Espaguete a Bolonhesa",
            Tag = "massas",
            Ingredientes = new() { "macarrão", "carne", "molho de tomate" }
        },
        new Receita
        {
            Id = 2,
            Nome = "Bolo de Chocolate",
            Tag = "doces",
            Ingredientes = new() { "farinha", "chocolate", "ovos" }
        },
        new Receita
        {
            Id = 3,
            Nome = "Frango Grelhado",
            Tag = "aves",
            Ingredientes = new() { "frango", "alho", "sal", "azeite" }
        },
        new Receita
        {
            Id = 4,
            Nome = "Arroz Carreteiro",
            Tag = "pratos",
            Ingredientes = new() { "arroz", "carne seca", "cebola", "alho" }
        },
        new Receita
        {
            Id = 5,
            Nome = "Salada Caesar",
            Tag = "saladas",
            Ingredientes = new() { "alface", "frango", "croutons", "molho caesar" }
        },
        new Receita
        {
            Id = 6,
            Nome = "Panqueca de Carne",
            Tag = "massas",
            Ingredientes = new() { "farinha", "leite", "ovos", "carne moída", "molho de tomate" }
        },
        new Receita
        {
            Id = 7,
            Nome = "Mousse de Maracujá",
            Tag = "doces",
            Ingredientes = new() { "maracujá", "leite condensado", "creme de leite" }
        }
    };
}
