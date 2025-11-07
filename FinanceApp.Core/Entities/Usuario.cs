namespace FinanceApp.Core.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User";
    
    public ICollection<Transacao>? Transacoes { get; set; }
}
