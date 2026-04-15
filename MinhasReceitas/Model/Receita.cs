namespace MinhasReceitas.Model
{
    public class Receita
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tag { get; set; } = string.Empty;
        public List<string> Ingredientes { get; set; } = new();
    }
}