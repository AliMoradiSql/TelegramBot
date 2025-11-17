using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using ShopBot.Core.Settings;

namespace ShopBot.API.Controllers;

[ApiController]
[Route("api/telegram/setup")]
public class WebhookSetupController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly TelegramWebhookSettings _settings;
    private readonly string _managementToken;

    public WebhookSetupController(IHttpClientFactory httpClientFactory, IConfiguration configuration, TelegramWebhookSettings settings)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _settings = settings;
        _managementToken = _configuration["ManagementToken"] ?? string.Empty;
    }

    [HttpPost("set-webhook")]
    public async Task<IActionResult> SetWebhook()
    {
       // if (!AuthorizeManagement(Request)) return Unauthorized();
        var token = _configuration["TelegramBotToken"] ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token)) return BadRequest("Telegram bot token is missing");

        var url = _settings.WebhookUrl;
        if (string.IsNullOrWhiteSpace(url)) return BadRequest("WebhookUrl is not configured");

        var http = _httpClientFactory.CreateClient();
        var payload = new Dictionary<string, object?>
        {
            ["url"] = url,
            ["secret_token"] = _settings.SecretToken
        };

        var resp = await http.PostAsJsonAsync($"https://api.telegram.org/bot{token}/setWebhook", payload);
        var content = await resp.Content.ReadAsStringAsync();
        return StatusCode((int)resp.StatusCode, content);
    }

    [HttpPost("delete-webhook")]
    public async Task<IActionResult> DeleteWebhook()
    {
        //if (!AuthorizeManagement(Request)) return Unauthorized();
        var token = _configuration["TelegramBotToken"] ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token)) return BadRequest("Telegram bot token is missing");

        var http = _httpClientFactory.CreateClient();
        var resp = await http.PostAsync($"https://api.telegram.org/bot{token}/deleteWebhook", null);
        var content = await resp.Content.ReadAsStringAsync();
        return StatusCode((int)resp.StatusCode, content);
    }
    private bool AuthorizeManagement(HttpRequest request)
    {
        if (string.IsNullOrWhiteSpace(_managementToken)) return false;
        if (!request.Headers.TryGetValue("X-Management-Token", out var header)) return false;
        return string.Equals(header.ToString(), _managementToken, StringComparison.Ordinal);
    }
}


