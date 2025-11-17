namespace ShopBot.Core.Interfaces;

public interface ITelegramBotService
{
    Task SendTextMessageAsync(long chatId, string text, object? replyMarkup = null);
    Task SendPhotoAsync(long chatId, string photoUrl, string? caption = null, object? replyMarkup = null);
    Task SendPhotoAsync(long chatId, Stream photoStream, string fileName, string? caption = null, object? replyMarkup = null);
    Task SendDocumentAsync(long chatId, string documentUrl, string? caption = null);
    Task EditMessageTextAsync(long chatId, int messageId, string text, object? replyMarkup = null);
    Task EditMessageReplyMarkupAsync(long chatId, int messageId, object? replyMarkup = null);
    Task DeleteMessageAsync(long chatId, int messageId);
    Task<bool> AnswerCallbackQueryAsync(string callbackQueryId, string? text = null, bool showAlert = false);
}
