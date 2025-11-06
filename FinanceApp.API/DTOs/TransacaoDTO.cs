namespace FinanceApp.API.DTOs;

public class TransacaoCreateDTO
{
    public decimal Valor { get; set; }
    public DateTime Data { get; set; } = DateTime.Now;
    public string Descricao { get; set; } = string.Empty;

    public int UsuarioId { get; set; }
    public int CategoriaId { get; set; }
}

public class TransacaoReadDTO
{
    public int Id { get; set; }
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public string Descricao { get; set; } = string.Empty;

    public string CategoriaNome { get; set; } = string.Empty;
    public string UsuarioNome { get; set; } = string.Empty;
}
