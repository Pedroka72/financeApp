namespace FinanceApp.Core.Entities;

public class Transacao
{
    public int Id { get; set; }
    public decimal Valor { get; set; }
    public DateTime Data { get; set; } = DateTime.Now;
    public string Descricao { get; set; } = string.Empty;

   // Relacionamento com Usuario
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    // Relacionamento com Categoria
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
}
