using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions.Repositories;

namespace MediaService.Application.UseCase.V1.Commands.Post;

public sealed class ReviewPostCommandHandler : ICommandHandler<ReviewPostCommand, Success>
{
    private readonly IPostRepository _postRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOutboxEventConsumerRepository _outboxEventConsumerRepository;
    
    public ReviewPostCommandHandler(IPostRepository postRepository, IUnitOfWork unitOfWork, IOutboxEventConsumerRepository outboxEventConsumerRepository)
    {
        _postRepository = postRepository;
        _unitOfWork = unitOfWork;
        _outboxEventConsumerRepository = outboxEventConsumerRepository;
    }
    
    public Task<Result<Success>> Handle(ReviewPostCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}