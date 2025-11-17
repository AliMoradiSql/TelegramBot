using MediatR;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using ShopBot.Features.Users;
using ShopBot.Core.Interfaces;
using ShopBot.Core.Settings;

namespace ShopBot.API.Services;

public class UpdateHandlerService
{
    private readonly ITelegramBotClient _botClient;
    private readonly IMediator _mediator;
    private readonly ILogger<UpdateHandlerService> _logger;
    private readonly ITelegramBotService _telegramService;
    private readonly IWooCommerceClient _wooClient;
    private readonly WooCommerceSettings _wooSettings;
    private readonly ImageCollageService _imageCollageService;

    public UpdateHandlerService(
        ITelegramBotClient botClient,
        IMediator mediator,
        ILogger<UpdateHandlerService> logger,
        ITelegramBotService telegramService,
        IWooCommerceClient wooClient,
        WooCommerceSettings wooSettings,
        ImageCollageService imageCollageService)
    {
        _botClient = botClient;
        _mediator = mediator;
        _logger = logger;
        _telegramService = telegramService;
        _wooClient = wooClient;
        _wooSettings = wooSettings;
        _imageCollageService = imageCollageService;
    }

    public async Task HandleUpdateAsync(Update update, CancellationToken cancellationToken)
    {
        var handler = update.Type switch
        {
            UpdateType.Message => BotOnMessageReceived(update.Message!, cancellationToken),
            UpdateType.CallbackQuery => BotOnCallbackQueryReceived(update.CallbackQuery!, cancellationToken),
            _ => UnknownUpdateHandlerAsync(update, cancellationToken)
        };

        await handler;
    }

    private async Task BotOnMessageReceived(Message message, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Receive message type: {MessageType}", message.Type);
        
        if (message.Type != MessageType.Text)
            return;

        var action = message.Text!.Split(' ')[0] switch
        {
            "/start" => HandleStartCommand(message, cancellationToken),
            "/menu" => ShowMainMenu(message.Chat.Id, cancellationToken),
            "/help" => ShowHelp(message.Chat.Id, cancellationToken),
            _ => HandleTextMessage(message, cancellationToken)
        };

        await action;
    }

    private async Task HandleStartCommand(Message message, CancellationToken cancellationToken)
    {
        // Register or update user
        var result = await _mediator.Send(new RegisterUser.Command(message.From!), cancellationToken);

        if (result.IsSuccess)
        {
            var welcomeText = $"سلام {message.From!.FirstName} عزیز! 🌸\n\n" +
                            "به فروشگاه پوشاک زنانه ما خوش آمدید.\n" +
                            "برای مشاهده محصولات از منوی زیر استفاده کنید:";

            await _telegramService.SendTextMessageAsync(message.Chat.Id, welcomeText, GetMainMenuKeyboard());
            await ShowCategories(message.Chat.Id, cancellationToken);
        }
    }

    private async Task ShowMainMenu(long chatId, CancellationToken cancellationToken)
    {
        await _telegramService.SendTextMessageAsync(
            chatId,
            "منوی اصلی:",
            GetMainMenuKeyboard());
    }

    private async Task ShowHelp(long chatId, CancellationToken cancellationToken)
    {
        var helpText = "🛍 راهنمای استفاده از ربات:\n\n" +
                      "📱 محصولات - مشاهده لیست محصولات\n" +
                      "📂 دسته‌بندی‌ها - مشاهده دسته‌بندی محصولات\n" +
                      "🛒 سبد خرید - مشاهده سبد خرید شما\n" +
                      "📋 سفارشات من - مشاهده سفارشات قبلی\n" +
                      "📞 پشتیبانی - ارتباط با پشتیبانی\n\n" +
                      "برای شروع می‌توانید از منوی زیر استفاده کنید.";

        await _telegramService.SendTextMessageAsync(chatId, helpText, GetMainMenuKeyboard());
    }

    private async Task HandleTextMessage(Message message, CancellationToken cancellationToken)
    {
        var text = message.Text!;
        
        var action = text switch
        {
            "📱 محصولات" => ShowProducts(message.Chat.Id, cancellationToken),
            "📂 دسته‌بندی‌ها" => ShowCategories(message.Chat.Id, cancellationToken),
            "🛒 سبد خرید" => ShowCart(message.Chat.Id, message.From!.Id.ToString(), cancellationToken),
            "📋 سفارشات من" => ShowOrders(message.Chat.Id, message.From!.Id.ToString(), cancellationToken),
            "📞 پشتیبانی" => ShowSupport(message.Chat.Id, cancellationToken),
            _ => ShowMainMenu(message.Chat.Id, cancellationToken)
        };

        await action;
    }

    private async Task ShowProducts(long chatId, CancellationToken cancellationToken)
    {
        await _telegramService.SendTextMessageAsync(chatId, "لطفاً ابتدا یک دسته‌بندی را انتخاب کنید:");
        await ShowCategories(chatId, cancellationToken);
    }

    private async Task ShowCategories(long chatId, CancellationToken cancellationToken)
    {
        var page = 1;
        var perPage = 10;
        var (categories, totalPages) = await _wooClient.GetCategoriesAsync(page, perPage, cancellationToken);

        var buttons = new List<List<Dictionary<string, string>>>();
        foreach (var chunk in categories.Chunk(2))
        {
            var row = new List<Dictionary<string, string>>();
            foreach (var cat in chunk)
            {
                row.Add(new Dictionary<string, string>
                {
                    ["text"] = cat.Name,
                    ["callback_data"] = $"cat:{cat.Id}:p1"
                });
            }
            buttons.Add(row);
        }

        if (totalPages > 1)
        {
            var nav = new List<Dictionary<string, string>>
            {
                new() { ["text"] = "بعدی ▶", ["callback_data"] = $"cats:page:2" }
            };
            buttons.Add(nav);
        }

        var markup = BuildInlineKeyboard(buttons);
        await _telegramService.SendTextMessageAsync(chatId, "📂 دسته‌بندی‌ها:", markup);
    }

    private async Task ShowCart(long chatId, string userId, CancellationToken cancellationToken)
    {
        await _telegramService.SendTextMessageAsync(chatId, "سبد خرید شما:");
        // TODO: Implement cart display
    }

    private async Task ShowOrders(long chatId, string userId, CancellationToken cancellationToken)
    {
        await _telegramService.SendTextMessageAsync(chatId, "سفارشات شما:");
        // TODO: Implement orders listing
    }

    private async Task ShowSupport(long chatId, CancellationToken cancellationToken)
    {
        var supportText = "📞 پشتیبانی فروشگاه\n\n" +
                         "شماره تماس: 09126813360\n" +
                         "ایمیل: darkoobposh@shop.com\n" +
                         "ساعات پاسخگویی: 9 صبح تا 8 شب";
        
        await _telegramService.SendTextMessageAsync(chatId, supportText);
    }

    private async Task BotOnCallbackQueryReceived(CallbackQuery callbackQuery, CancellationToken cancellationToken)
    {
        await _telegramService.AnswerCallbackQueryAsync(callbackQuery.Id);
        
        // Handle callback data
        var data = callbackQuery.Data!.Split(':');
        var action = data[0];

        switch (action)
        {
            case "cats":
            {
                // categories pagination: cats:page:{n}
                var page = int.Parse(data[2]);
                await ShowCategoriesPage(callbackQuery.Message!.Chat.Id, page, cancellationToken);
                break;
            }
            case "cat":
            {
                // category selected: cat:{id}:p{n}
                var categoryId = int.Parse(data[1]);
                var pageToken = data[2];
                var page = int.Parse(pageToken.TrimStart('p'));
                await ShowCategoryProducts(callbackQuery.Message!.Chat.Id, categoryId, page, cancellationToken);
                break;
            }
            case "prod":
            {
                var productId = long.Parse(data[1]);
                int? catId = null; int? page = null;
                if (data.Length >= 4)
                {
                    catId = int.TryParse(data[2], out var c) ? c : null;
                    var pageToken = data[3];
                    page = int.TryParse(pageToken.TrimStart('p'), out var p) ? p : null;
                }
                await ShowProductDetail(callbackQuery.Message!.Chat.Id, productId, cancellationToken, catId, page);
                break;
            }
        }
    }

    private async Task ShowProductDetail(long chatId, long productId, CancellationToken cancellationToken, int? categoryId = null, int? page = null)
    {
        var product = await _wooClient.GetProductAsync(productId, cancellationToken);
        if (product == null)
        {
            await _telegramService.SendTextMessageAsync(chatId, "❌ محصول یافت نشد.");
            return;
        }

        // Send up to 2 product images first, with product name as caption on the first
        if (product.Images != null && product.Images.Count > 0)
        {
            var first = product.Images[0].Src;
            if (!string.IsNullOrWhiteSpace(first))
            {
                await _telegramService.SendPhotoAsync(chatId, first, product.Name);
            }
            if (product.Images.Count > 1)
            {
                var second = product.Images[1].Src;
                if (!string.IsNullOrWhiteSpace(second))
                {
                    await _telegramService.SendPhotoAsync(chatId, second);
                }
            }
        }

        var price = string.IsNullOrWhiteSpace(product.Sale_Price) ? product.Price : product.Sale_Price;
        var priceLine = string.IsNullOrWhiteSpace(product.Sale_Price)
            ? $"💵 قیمت: {product.Price}"
            : $"💵 قیمت: {product.Sale_Price} (تخفیف)\nقیمت قبل: {product.Regular_Price}";

        var stockLine = product.Stock_Status == "instock"
            ? (product.Stock_Quantity.HasValue ? $"✅ موجود | تعداد: {product.Stock_Quantity}" : "✅ موجود")
            : "❌ ناموجود";

        // Colors from variations (if any)
        var variations = await _wooClient.GetProductVariationsAsync(productId, cancellationToken);
        var colorNames = variations
            .SelectMany(v => v.Attributes)
            .Where(a =>
                a.Name.Contains("color", StringComparison.OrdinalIgnoreCase) ||
                a.Name.Contains("رنگ", StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Option)
            .Where(o => !string.IsNullOrWhiteSpace(o))
            .Distinct()
            .ToList();

        var colorsLine = colorNames.Count > 0 ? "\nرنگ‌ها: " + string.Join("، ", colorNames) : string.Empty;

        var text = $"<b>{product.Name}</b>\n\n{priceLine}\n{stockLine}{colorsLine}";

        var url = AppendUtm(product.Permalink, "telegram", null);
        var buttons = new List<List<Dictionary<string, string>>>();
        buttons.Add(new List<Dictionary<string, string>> { new() { ["text"] = "مشاهده و خرید در وب‌سایت", ["url"] = url } });
        if (categoryId.HasValue && page.HasValue)
        {
            buttons.Add(new List<Dictionary<string, string>> { new() { ["text"] = "بازگشت به لیست محصولات", ["callback_data"] = $"cat:{categoryId.Value}:p{page.Value}" } });
        }
        var markup = BuildInlineKeyboard(buttons);
        await _telegramService.SendTextMessageAsync(chatId, text, markup);
    }

    private async Task AddProductToCart(long chatId, string userId, string productId, CancellationToken cancellationToken)
    {
        // TODO: Implement add to cart
        await _telegramService.SendTextMessageAsync(chatId, "محصول به سبد خرید اضافه شد ✅");
    }

    private Task UnknownUpdateHandlerAsync(Update update, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Unknown update type: {UpdateType}", update.Type);
        return Task.CompletedTask;
    }

    private object GetMainMenuKeyboard()
    {
        return new ReplyKeyboardMarkup(new[]
        {
            new KeyboardButton[] { "📱 محصولات", "📂 دسته‌بندی‌ها" },
            new KeyboardButton[] { "📞 پشتیبانی" }
        })
        {
            ResizeKeyboard = true
        };
    }

    public async Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        var ErrorMessage = exception switch
        {
            ApiRequestException apiRequestException => $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
            _ => exception.ToString()
        };

        _logger.LogInformation("HandleError: {ErrorMessage}", ErrorMessage);

        if (exception is RequestException)
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
    }

    private async Task ShowCategoriesPage(long chatId, int page, CancellationToken cancellationToken)
    {
        var perPage = 10;
        var (categories, totalPages) = await _wooClient.GetCategoriesAsync(page, perPage, cancellationToken);

        var buttons = new List<List<Dictionary<string, string>>>();
        foreach (var chunk in categories.Chunk(2))
        {
            var row = new List<Dictionary<string, string>>();
            foreach (var cat in chunk)
            {
                row.Add(new Dictionary<string, string>
                {
                    ["text"] = cat.Name,
                    ["callback_data"] = $"cat:{cat.Id}:p1"
                });
            }
            buttons.Add(row);
        }

        var nav = new List<Dictionary<string, string>>();
        if (page > 1) nav.Add(new Dictionary<string, string> { ["text"] = "◀ قبلی", ["callback_data"] = $"cats:page:{page - 1}" });
        if (page < totalPages) nav.Add(new Dictionary<string, string> { ["text"] = "بعدی ▶", ["callback_data"] = $"cats:page:{page + 1}" });
        if (nav.Count > 0) buttons.Add(nav);

        var markup = BuildInlineKeyboard(buttons);
        await _telegramService.SendTextMessageAsync(chatId, "📂 دسته‌بندی‌ها:", markup);
    }

    private async Task ShowCategoryProducts(long chatId, int categoryId, int page, CancellationToken cancellationToken)
    {
        var perPage = _wooSettings.DefaultPerPage > 0 ? _wooSettings.DefaultPerPage : 10;
        var (products, totalPages) = await _wooClient.GetProductsAsync(categoryId, page, perPage, cancellationToken);

        if (products.Count == 0)
        {
            await _telegramService.SendTextMessageAsync(chatId, "محصولی یافت نشد.");
            return;
        }

        // Create and send product collage first
        try 
        {
            var imageUrls = products
                .Where(p => p.Images != null && p.Images.Count > 0)
                .Select(p => p.Images.FirstOrDefault()?.Src)
                .Where(url => !string.IsNullOrWhiteSpace(url))
                .Cast<string>()
                .ToList();

            if (imageUrls.Count > 0)
            {
                using var collageStream = await _imageCollageService.CreateProductCollageAsync(imageUrls, cancellationToken);
                if (collageStream != null)
                {
                    await _telegramService.SendPhotoAsync(chatId, collageStream, "products_collage.jpg", "📱 محصولات این دسته‌بندی");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to create product collage for category {CategoryId}", categoryId);
        }

        // Then create and send product buttons
        var buttons = new List<List<Dictionary<string, string>>>();
        foreach (var p in products)
        {
            var hasImage = !string.IsNullOrWhiteSpace(p.Images?.FirstOrDefault()?.Src);
            var icon = hasImage ? "🖼️" : "📦";
            var price = string.IsNullOrWhiteSpace(p.Sale_Price) ? p.Price : p.Sale_Price;
            long num;
            var formattedPrice = long.TryParse(price, out num)
                ? num.ToString("N0")        
                : price;                    

            var pricePart = string.IsNullOrWhiteSpace(price)
                ? string.Empty
                : $" | 💵 {formattedPrice}";
            buttons.Add(new List<Dictionary<string, string>>
            {
                new() { ["text"] = $" {p.Name}{pricePart}", ["callback_data"] = $"prod:{p.Id}:{categoryId}:p{page}" }
            });
        }

        var nav = new List<Dictionary<string, string>>();
        if (page > 1) nav.Add(new Dictionary<string, string> { ["text"] = "◀ قبلی", ["callback_data"] = $"cat:{categoryId}:p{page - 1}" });
        nav.Add(new Dictionary<string, string> { ["text"] = "بازگشت به دسته‌ها", ["callback_data"] = $"cats:page:1" });
        if (page < totalPages) nav.Add(new Dictionary<string, string> { ["text"] = "بعدی ▶", ["callback_data"] = $"cat:{categoryId}:p{page + 1}" });
        if (nav.Count > 0) buttons.Add(nav);

        var markup = BuildInlineKeyboard(buttons);
        await _telegramService.SendTextMessageAsync(chatId, "📱 محصولات:", markup);
    }

    private static object BuildInlineKeyboard(List<List<Dictionary<string, string>>> rows)
    {
        return new Dictionary<string, object>
        {
            ["inline_keyboard"] = rows
        };
    }

    private string AppendUtm(string url, string source, string? userId)
    {
        var sep = url.Contains('?') ? '&' : '?';
        var uid = string.IsNullOrWhiteSpace(userId) ? string.Empty : $"&utm_user={Uri.EscapeDataString(userId)}";
        return $"{url}{sep}utm_source={Uri.EscapeDataString(source)}{uid}";
    }
}
