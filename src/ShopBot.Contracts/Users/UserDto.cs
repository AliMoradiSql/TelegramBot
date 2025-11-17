namespace ShopBot.Contracts.Users;

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public long TelegramId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? Username { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsAdmin { get; set; }
    public bool IsBlocked { get; set; }
}
