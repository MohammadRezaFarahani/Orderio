using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Users;

internal sealed class UpdateProfileCommandHandler(IUserRepository users, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : ICommandHandler<UpdateProfileCommand>
{
    public async Task<Result> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(UserErrors.NotFound);
        }

        user.UpdateProfile(request.FirstName, request.LastName, timeProvider.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
