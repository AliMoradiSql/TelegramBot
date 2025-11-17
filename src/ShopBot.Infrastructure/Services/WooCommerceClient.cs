using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ShopBot.Core.Interfaces;
using ShopBot.Core.Settings;

namespace ShopBot.Infrastructure.Services;

public class WooCommerceClient : IWooCommerceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<WooCommerceClient> _logger;
    private readonly WooCommerceSettings _settings;
    private readonly IMemoryCache _cache;
    private readonly IDistributedCache _distributed;
    private readonly HybridCache _hybrid;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly bool _configured;

    public WooCommerceClient(HttpClient http, ILogger<WooCommerceClient> logger, WooCommerceSettings settings, IMemoryCache cache, IDistributedCache distributed, HybridCache hybrid)
    {
        _http = http;
        _logger = logger;
        _settings = settings;
        _cache = cache;
        _distributed = distributed;
        _hybrid = hybrid;

        _configured = !string.IsNullOrWhiteSpace(_settings.BaseUrl)
            && !string.IsNullOrWhiteSpace(_settings.ConsumerKey)
            && !string.IsNullOrWhiteSpace(_settings.ConsumerSecret);

        if (_configured)
        {
            _http.BaseAddress = new Uri(new Uri(_settings.BaseUrl), "/wp-json/wc/v3/");
            var credentialBytes = Encoding.UTF8.GetBytes($"{_settings.ConsumerKey}:{_settings.ConsumerSecret}");
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(credentialBytes));
        }

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    public async Task<(IReadOnlyList<WooCategory> categories, int totalPages)> GetCategoriesAsync(int page = 1, int perPage = 50, CancellationToken cancellationToken = default)
    {
        if (!_configured)
        {
            _logger.LogWarning("WooCommerce is not configured. Returning empty categories.");
            return (Array.Empty<WooCategory>(), 1);
        }
        var key = $"woo:categories:p{page}:pp{perPage}";
        var cached = await _hybrid.GetOrCreateAsync<(IReadOnlyList<WooCategory> categories, int totalPages)>(key, async ct =>
        {
            var url = $"products/categories?per_page={perPage}&page={page}&hide_empty=true";
            using var resp = await _http.GetAsync(url, ct);
            resp.EnsureSuccessStatusCode();
            var data = await resp.Content.ReadFromJsonAsync<List<WooCategory>>(_jsonOptions, ct) ?? new List<WooCategory>();
            var totalPages = ParseTotalPages(resp.Headers);
            return ((IReadOnlyList<WooCategory>)data, totalPages);
        }, options: null, tags: new[] { "woo", "cats" }, cancellationToken: cancellationToken);
        return cached;
    }

    public async Task<(IReadOnlyList<WooProduct> products, int totalPages)> GetProductsAsync(int? categoryId = null, int page = 1, int perPage = 20, CancellationToken cancellationToken = default)
    {
        if (!_configured)
        {
            _logger.LogWarning("WooCommerce is not configured. Returning empty products.");
            return (Array.Empty<WooProduct>(), 1);
        }
        var key = $"woo:products:cat{categoryId}:p{page}:pp{perPage}";
        var cached = await _hybrid.GetOrCreateAsync<(IReadOnlyList<WooProduct> products, int totalPages)>(key, async ct =>
        {
            var url = new StringBuilder($"products?status=publish&per_page={perPage}&page={page}&stock_status=instock");
            if (categoryId.HasValue)
                url.Append($"&category={categoryId.Value}");

            using var resp = await _http.GetAsync(url.ToString(), ct);
            resp.EnsureSuccessStatusCode();
            var data = await resp.Content.ReadFromJsonAsync<List<WooProduct>>(_jsonOptions, ct) ?? new List<WooProduct>();
            // Additional safety filter: ensure quantity > 0 when managed
            var filtered = data.Where(p => p.Stock_Status == "instock" && (!p.Manage_Stock || (p.Stock_Quantity ?? 1) > 0)).ToList();
            var totalPages = ParseTotalPages(resp.Headers);
            return ((IReadOnlyList<WooProduct>)filtered, totalPages);
        }, options: null, tags: new[] { "woo", "prods" }, cancellationToken: cancellationToken);
        return cached;
    }

    public async Task<WooProduct?> GetProductAsync(long id, CancellationToken cancellationToken = default)
    {
        if (!_configured)
        {
            _logger.LogWarning("WooCommerce is not configured. Returning null product.");
            return null;
        }
        var key = $"woo:product:{id}";
        var cached = await _hybrid.GetOrCreateAsync<WooProduct?>(key, async ct =>
        {
            using var resp = await _http.GetAsync($"products/{id}", ct);
            if (!resp.IsSuccessStatusCode)
                return null;
            var data = await resp.Content.ReadFromJsonAsync<WooProduct>(_jsonOptions, ct);
            return data;
        }, options: null, tags: new[] { "woo", "prod" }, cancellationToken: cancellationToken);
        return cached;
    }

    public async Task<IReadOnlyList<WooVariation>> GetProductVariationsAsync(long productId, CancellationToken cancellationToken = default)
    {
        if (!_configured)
        {
            _logger.LogWarning("WooCommerce is not configured. Returning empty variations.");
            return Array.Empty<WooVariation>();
        }
        var key = $"woo:product:{productId}:variations";
        var cached = await _hybrid.GetOrCreateAsync<List<WooVariation>>(key, async ct =>
        {
            using var resp = await _http.GetAsync($"products/{productId}/variations?per_page=100", ct);
            resp.EnsureSuccessStatusCode();
            var data = await resp.Content.ReadFromJsonAsync<List<WooVariation>>(_jsonOptions, ct) ?? new List<WooVariation>();
            return data;
        }, options: null, tags: new[] { "woo", "vars" }, cancellationToken: cancellationToken);
        return cached;
    }

    private async Task<T?> GetFromDistributed<T>(string key, CancellationToken ct)
    {
        try
        {
            var bytes = await _distributed.GetAsync(key, ct);
            if (bytes == null) return default;
            return JsonSerializer.Deserialize<T>(bytes, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Distributed cache get failed for key {Key}", key);
            return default;
        }
    }

    private async Task SetToDistributed<T>(string key, T value, CancellationToken ct)
    {
        try
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(value, _jsonOptions);
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_settings.CacheSeconds)
            };
            await _distributed.SetAsync(key, bytes, options, ct);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Distributed cache set failed for key {Key}", key);
        }
    }

    private static int ParseTotalPages(System.Net.Http.Headers.HttpResponseHeaders headers)
    {
        if (headers.TryGetValues("X-WP-TotalPages", out var values) && int.TryParse(values.FirstOrDefault(), out var totalPages))
            return totalPages;
        return 1;
    }
}


