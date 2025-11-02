namespace ReceitasMVC.Models
{
    public enum CategoriaReceita
    {
        Doce,
        Salgada,
        Fitness,
        Vegana,
        Bebidas
    }

    public class Receita
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Ingredientes { get; set; } = string.Empty;
        public string ModoPreparo { get; set; } = string.Empty;
        public CategoriaReceita Categoria { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;
    }
}
