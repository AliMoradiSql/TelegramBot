using MediatR;
using ShopBot.API.Services;
using ShopBot.Core.Interfaces;
using ShopBot.Core.Settings;
using ShopBot.Infrastructure.Data;
using ShopBot.Infrastructure.Repositories;
using ShopBot.Infrastructure.Services;
using Telegram.Bot;
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure MongoDB
var mongoConnection = builder.Configuration.GetConnectionString("MongoDb");
var mongoDbSettings = builder.Configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();
if (mongoDbSettings is null)
{
    mongoDbSettings = new MongoDbSettings();
}
if (!string.IsNullOrWhiteSpace(mongoConnection))
{
    mongoDbSettings.ConnectionString = mongoConnection!;
}
builder.Services.AddSingleton(mongoDbSettings!);
builder.Services.AddSingleton<MongoDbContext>();

var botToken = builder.Configuration["TelegramBotToken"];
if (string.IsNullOrWhiteSpace(botToken))
{
    throw new InvalidOperationException("TelegramBotToken در appsettings.json تنظیم نشده است.");
}

// 2) رجیستر کردن کلاینت تلگرام در DI
builder.Services
    .AddHttpClient("telegram_bot_client")
    .AddTypedClient<Telegram.Bot.ITelegramBotClient>((httpClient, sp) =>
        new Telegram.Bot.TelegramBotClient(botToken, httpClient));

// Configure Telegram Bot via direct HTTP
builder.Services.AddHttpClient<ITelegramBotService, TelegramBotService>();

// Webhook settings
var webhookSettings = builder.Configuration.GetSection("TelegramWebhook").Get<TelegramWebhookSettings>() ?? new TelegramWebhookSettings();
builder.Services.AddSingleton(webhookSettings);

// WooCommerce settings and client
var wooSettings = builder.Configuration.GetSection("WooCommerce").Get<WooCommerceSettings>() ?? new WooCommerceSettings();
builder.Services.AddSingleton(wooSettings);
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromSeconds(wooSettings.CacheSeconds)
    };
});
builder.Services.AddHttpClient<IWooCommerceClient, WooCommerceClient>();

// Configure repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Configure MediatR
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(ShopBot.Features.Users.RegisterUser).Assembly);
});

// Configure services
builder.Services.AddScoped<UpdateHandlerService>();
builder.Services.AddHttpClient<ImageCollageService>();
builder.Services.AddScoped<ImageCollageService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => "OK");

app.Run();