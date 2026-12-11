using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Users;

internal sealed class DeleteUserCommandHandler(IUserRepository users, IUnitOfWork unitOfWork) : ICommandHandler<DeleteUserCommand>
{
    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        if (request.ActorId == request.UserId)
        {
            return Result.Failure(UserErrors.CannotModifySelf);
        }

        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(UserErrors.NotFound);
        }

        users.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
