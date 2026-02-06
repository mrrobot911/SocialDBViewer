namespace SocialDBViewer.Application.Interfaces;

using SocialDBViewer.Domain.Entities;

public interface IMessageRepository
{
    Task<List<Message>> GetMessagesByAuthorIdsAsync(List<int> authorIds, DateTime sinceDate, CancellationToken ct = default);
}
