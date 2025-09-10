namespace Baguette.Application.Interfaces;
public interface IGenerateJwtToken
{
    Task<string> GenerateJwtToken(Guid userId, string maintenanceUser = null, CancellationToken cancellationToken = default);
}