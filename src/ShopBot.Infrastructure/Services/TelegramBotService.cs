using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using ShopBot.Core.Interfaces;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace ShopBot.Infrastructure.Services;

public class TelegramBotService : ITelegramBotService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly ILogger<TelegramBotService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public TelegramBotService(HttpClient httpClient, IConfiguration configuration, ILogger<TelegramBotService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        var token = configuration["TelegramBotToken"] ?? "";
        _baseUrl = $"https://api.telegram.org/bot{token}";
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    public async Task SendTextMessageAsync(long chatId, string text, object? replyMarkup = null)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["text"] = text,
            ["parse_mode"] = "HTML"
        };

        if (replyMarkup != null)
        {
            payload["reply_markup"] = replyMarkup;
        }

        await SendRequestAsync("sendMessage", payload);
    }

    public async Task SendPhotoAsync(long chatId, string photoUrl, string? caption = null, object? replyMarkup = null)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["photo"] = photoUrl,
            ["parse_mode"] = "HTML"
        };

        if (!string.IsNullOrWhiteSpace(caption))
        {
            payload["caption"] = caption;
        }

        if (replyMarkup != null)
        {
            payload["reply_markup"] = replyMarkup;
        }

        await SendRequestAsync("sendPhoto", payload);
    }

    public async Task SendPhotoAsync(long chatId, Stream photoStream, string fileName, string? caption = null, object? replyMarkup = null)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            
            content.Add(new StringContent(chatId.ToString()), "chat_id");
            content.Add(new StringContent("HTML"), "parse_mode");
            
            if (!string.IsNullOrWhiteSpace(caption))
            {
                content.Add(new StringContent(caption), "caption");
            }

            if (replyMarkup != null)
            {
                var replyMarkupJson = System.Text.Json.JsonSerializer.Serialize(replyMarkup, _jsonOptions);
                content.Add(new StringContent(replyMarkupJson), "reply_markup");
            }

            var streamContent = new StreamContent(photoStream);
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
            content.Add(streamContent, "photo", fileName);

            _logger.LogDebug("Sending photo from stream to Telegram API");
            
            var response = await _httpClient.PostAsync($"{_baseUrl}/sendPhoto", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Telegram API photo upload failed. Status: {StatusCode}, Response: {ErrorContent}", 
                    response.StatusCode, errorContent);
            }
            else
            {
                _logger.LogDebug("Telegram API photo upload successful");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while sending photo from stream to Telegram API");
        }
    }

    public async Task SendDocumentAsync(long chatId, string documentUrl, string? caption = null)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["document"] = documentUrl,
            ["caption"] = caption,
            ["parse_mode"] = "HTML"
        };
        await SendRequestAsync("sendDocument", payload);
    }

    public async Task EditMessageTextAsync(long chatId, int messageId, string text, object? replyMarkup = null)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["message_id"] = messageId,
            ["text"] = text,
            ["parse_mode"] = "HTML"
        };

        if (replyMarkup != null)
        {
            payload["reply_markup"] = replyMarkup;
        }

        await SendRequestAsync("editMessageText", payload);
    }

    public async Task EditMessageReplyMarkupAsync(long chatId, int messageId, object? replyMarkup = null)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["message_id"] = messageId
        };

        if (replyMarkup != null)
        {
            payload["reply_markup"] = replyMarkup;
        }

        await SendRequestAsync("editMessageReplyMarkup", payload);
    }

    public async Task DeleteMessageAsync(long chatId, int messageId)
    {
        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["message_id"] = messageId
        };
        await SendRequestAsync("deleteMessage", payload);
    }

    public async Task<bool> AnswerCallbackQueryAsync(string callbackQueryId, string? text = null, bool showAlert = false)
    {
        var payload = new Dictionary<string, object?>
        {
            ["callback_query_id"] = callbackQueryId,
            ["show_alert"] = showAlert
        };
        if (!string.IsNullOrWhiteSpace(text))
        {
            payload["text"] = text;
        }
        
        try
        {
            var json = JsonSerializer.Serialize(payload, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync($"{_baseUrl}/answerCallbackQuery", content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while answering callback query");
            return false;
        }
    }

    private async Task SendRequestAsync(string method, Dictionary<string, object?> payload)
    {
        try
        {
            var json = JsonSerializer.Serialize(payload, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            _logger.LogDebug("Sending Telegram API request to {Method} with payload: {Payload}", method, json);
            
            var response = await _httpClient.PostAsync($"{_baseUrl}/{method}", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Telegram API request failed. Status: {StatusCode}, Response: {ErrorContent}", 
                    response.StatusCode, errorContent);
                
                // Don't throw exception to avoid breaking the bot, just log the error
            }
            else
            {
                _logger.LogDebug("Telegram API request successful for method {Method}", method);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while sending Telegram API request to {Method}", method);
        }
    }
}
