using MediaService.Contract.Services.Test;
namespace MediaService.Application.UseCase.V1.Commands.Test;

public sealed class TestCommandHandler
    : ICommandHandler<TestCommand>
{
    public async Task<Result> Handle(TestCommand request, CancellationToken cancellationToken)
    {
        return Result.Success(new Success("123", "Success"));
    }
}