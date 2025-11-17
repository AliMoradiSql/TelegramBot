using MediatR;
using ShopBot.Core.Common;
using ShopBot.Core.Entities;
using ShopBot.Core.Interfaces;
using ShopBot.Contracts.Users;
using TelegramUser = Telegram.Bot.Types.User;

namespace ShopBot.Features.Users;

public static class RegisterUser
{
    // Command
    public record Command(TelegramUser TelegramUser) : IRequest<Result<UserDto>>;

    // Handler
    public class Handler : IRequestHandler<Command, Result<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public Handler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<UserDto>> Handle(Command request, CancellationToken cancellationToken)
        {
            var telegramUser = request.TelegramUser;
            
            // Check if user already exists
            var existingUser = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.TelegramId == telegramUser.Id);

            if (existingUser != null)
            {
                // Update last activity
                existingUser.LastActivity = DateTime.UtcNow;
                await _unitOfWork.Users.UpdateAsync(existingUser);
                
                return Result.Success(new UserDto
                {
                    Id = existingUser.Id,
                    TelegramId = existingUser.TelegramId,
                    FirstName = existingUser.FirstName,
                    LastName = existingUser.LastName,
                    Username = existingUser.Username,
                    IsAdmin = existingUser.IsAdmin
                });
            }

            // Create new user
            var newUser = new User
            {
                TelegramId = telegramUser.Id,
                FirstName = telegramUser.FirstName ?? string.Empty,
                LastName = telegramUser.LastName,
                Username = telegramUser.Username,
                LastActivity = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(newUser);

            return Result.Success(new UserDto
            {
                Id = newUser.Id,
                TelegramId = newUser.TelegramId,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Username = newUser.Username,
                IsAdmin = newUser.IsAdmin
            });
        }
    }
}
