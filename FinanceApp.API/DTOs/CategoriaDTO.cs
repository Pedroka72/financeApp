namespace FinanceApp.API.DTOs;

public class CategoriaCreateDTO
{
    public string Nome { get; set; } = string.Empty;
}

public class CategoriaReadDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}
