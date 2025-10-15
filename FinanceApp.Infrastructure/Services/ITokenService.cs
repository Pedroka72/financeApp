public interface ITokenService
{
    string GenerateToken(FinanceApp.Core.Entities.Usuario user);
    DateTime GetExpiry();
}
