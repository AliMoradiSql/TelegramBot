using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Telegram.Bot.Types;
using ShopBot.API.Services;
using ShopBot.Core.Settings;

namespace ShopBot.API.Controllers;

[ApiController]
[Route("api/telegram/webhook")]
public class TelegramWebhookController : ControllerBase
{
    private readonly UpdateHandlerService _updateHandlerService;
    private readonly TelegramWebhookSettings _webhookSettings;

    public TelegramWebhookController(UpdateHandlerService updateHandlerService, TelegramWebhookSettings webhookSettings)
    {
        _updateHandlerService = updateHandlerService;
        _webhookSettings = webhookSettings;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Update update, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(_webhookSettings.SecretToken))
        {
            if (!Request.Headers.TryGetValue("X-Telegram-Bot-Api-Secret-Token", out StringValues headerValue))
                return Unauthorized();

            if (!StringValues.Equals(headerValue, _webhookSettings.SecretToken))
                return Unauthorized();
        }

        await _updateHandlerService.HandleUpdateAsync(update, cancellationToken);
        return Ok();
    }
}


