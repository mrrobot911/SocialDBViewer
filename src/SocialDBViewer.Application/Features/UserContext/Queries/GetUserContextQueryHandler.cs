namespace SocialDBViewer.Application.Features.UserContext.Queries;

using FluentValidation;
using Microsoft.Extensions.Logging;
using SocialDBViewer.Application.Common.Abstractions;
using SocialDBViewer.Application.Features.UserContext.Dtos;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Common;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.Exceptions;

public class GetUserContextQueryHandler : IRequestHandler<GetUserContextQuery, Result<UserContextDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IFriendRepository _friendRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IValidator<GetUserContextQuery> _validator;
    private readonly ILogger<GetUserContextQueryHandler> _logger;

    public GetUserContextQueryHandler(
        IUserRepository userRepository,
        IFriendRepository friendRepository,
        IMessageRepository messageRepository,
        IValidator<GetUserContextQuery> validator,
        ILogger<GetUserContextQueryHandler> logger)
    {
        _userRepository = userRepository;
        _friendRepository = friendRepository;
        _messageRepository = messageRepository;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<UserContextDto>> Handle(GetUserContextQuery request, CancellationToken ct = default)
    {
        var validationResult = await _validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            var firstError = validationResult.Errors.First();
            return Result<UserContextDto>.Failure(
                Error.Validation("Query.Invalid", firstError.ErrorMessage));
        }

        var userResult = await _userRepository.GetUserByNameAsync(request.UserName);
        if (userResult.IsFailure)
        {
            return Result<UserContextDto>.Failure(
                Error.NotFound("User.NotFound", $"User '{request.UserName}' not found"));
        }

        var user = userResult.Value;

        var friendIds = await _friendRepository.GetFriendIdsAsync(user.UserId);
        var friends = await _userRepository.GetUsersByIdsAsync(friendIds);

        var onlineFriends = friends.Where(f => f.Online).ToList();

        var subs = await _friendRepository.GetSubscriberRequestsAsync(user.UserId);
        var subIds = subs.Select(s => s.FromUserId).Distinct().ToList();
        var subscribers = await _userRepository.GetUsersByIdsAsync(subIds);

        var offers = await _friendRepository.GetFriendshipOffersAsync(user.UserId, user.LastVisit);
        var offerIds = offers.Select(o => o.FromUserId).Distinct().ToList();
        var friendshipOffers = await _userRepository.GetUsersByIdsAsync(offerIds);

        var messages = await _messageRepository.GetMessagesByAuthorIdsAsync(friendIds, user.LastVisit);
        var names = friends.ToDictionary(f => f.UserId, f => f.Name);

        var news = messages.Select(m => new NewsDto(
            m.AuthorId,
            names.TryGetValue(m.AuthorId, out var name) ? name : "Unknown",
            m.Text,
            m.Likes)).ToList();

        var dto = new UserContextDto(
            user,
            friends,
            onlineFriends,
            subscribers,
            friendshipOffers,
            news);
        return Result<UserContextDto>.Success(dto);
    }
}
