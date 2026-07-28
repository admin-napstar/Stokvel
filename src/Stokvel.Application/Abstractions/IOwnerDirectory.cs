namespace Stokvel.Application.Abstractions;

public record OwnerUser(string Id, string Name);

public interface IOwnerDirectory
{
    Task<IReadOnlyList<OwnerUser>> GetAllOwnersAsync(CancellationToken cancellationToken = default);
}
