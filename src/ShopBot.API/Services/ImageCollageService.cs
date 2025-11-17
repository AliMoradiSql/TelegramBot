using SkiaSharp;

namespace ShopBot.API.Services;

public class ImageCollageService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ImageCollageService> _logger;

    public ImageCollageService(HttpClient httpClient, ILogger<ImageCollageService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Stream?> CreateProductCollageAsync(List<string> imageUrls, CancellationToken cancellationToken = default)
    {
        if (imageUrls == null || imageUrls.Count == 0)
            return null;

        try
        {
            // Filter valid URLs and download images
            var images = new List<SKBitmap>();
            var downloadTasks = imageUrls.Take(6).Select(async url => // Max 6 images for performance
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(url))
                        return null;

                    var response = await _httpClient.GetAsync(url, cancellationToken);
                    if (!response.IsSuccessStatusCode)
                        return null;

                    var imageData = await response.Content.ReadAsByteArrayAsync(cancellationToken);
                    return SKBitmap.Decode(imageData);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Failed to download image from {Url}: {Error}", url, ex.Message);
                    return null;
                }
            });

            var downloadedImages = await Task.WhenAll(downloadTasks);
            images.AddRange(downloadedImages.Where(img => img != null)!);

            if (images.Count == 0)
                return null;

            // Calculate grid dimensions
            var imageCount = images.Count;
            var (cols, rows) = CalculateGridDimensions(imageCount);
            
            // Define collage dimensions
            const int cellSize = 200; // Each image will be 200x200
            const int padding = 4;
            var collageWidth = cols * cellSize + (cols - 1) * padding;
            var collageHeight = rows * cellSize + (rows - 1) * padding;
            
            // Create the collage
            using var surface = SKSurface.Create(new SKImageInfo(collageWidth, collageHeight));
            var canvas = surface.Canvas;
            
            // Fill background with white
            canvas.Clear(SKColors.White);
            
            // Add border
            using var borderPaint = new SKPaint
            {
                Style = SKPaintStyle.Stroke,
                Color = SKColors.LightGray,
                StrokeWidth = 2
            };
            canvas.DrawRect(0, 0, collageWidth, collageHeight, borderPaint);

            // Place images in grid
            for (int i = 0; i < images.Count; i++)
            {
                var row = i / cols;
                var col = i % cols;
                
                var x = col * (cellSize + padding);
                var y = row * (cellSize + padding);
                
                var destRect = new SKRect(x, y, x + cellSize, y + cellSize);
                
                // Resize and draw image
                using var resizedBitmap = ResizeImage(images[i], cellSize, cellSize);
                canvas.DrawBitmap(resizedBitmap, destRect);
                
                // Add border around each image
                canvas.DrawRect(destRect, borderPaint);
            }

            // No text overlay needed - the collage speaks for itself!

            // Convert to stream
            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Jpeg, 85);
            
            var stream = new MemoryStream();
            data.SaveTo(stream);
            stream.Position = 0;

            // Cleanup
            foreach (var img in images)
            {
                img.Dispose();
            }

            return stream;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create image collage");
            return null;
        }
    }

    private (int cols, int rows) CalculateGridDimensions(int imageCount)
    {
        return imageCount switch
        {
            1 => (1, 1),
            2 => (2, 1),
            3 => (3, 1),
            4 => (2, 2),
            5 => (3, 2),
            6 => (3, 2),
            _ => (3, (int)Math.Ceiling(imageCount / 3.0))
        };
    }

    private SKBitmap ResizeImage(SKBitmap original, int width, int height)
    {
        var info = new SKImageInfo(width, height);
        var resized = new SKBitmap(info);
        
        using var canvas = new SKCanvas(resized);
        using var paint = new SKPaint
        {
            IsAntialias = true,
            FilterQuality = SKFilterQuality.High
        };
        
        // Calculate scaling to maintain aspect ratio
        var scaleX = (float)width / original.Width;
        var scaleY = (float)height / original.Height;
        var scale = Math.Min(scaleX, scaleY);
        
        var scaledWidth = original.Width * scale;
        var scaledHeight = original.Height * scale;
        
        var x = (width - scaledWidth) / 2;
        var y = (height - scaledHeight) / 2;
        
        var destRect = new SKRect(x, y, x + scaledWidth, y + scaledHeight);
        
        // Fill background with light gray
        canvas.Clear(SKColors.WhiteSmoke);
        canvas.DrawBitmap(original, destRect, paint);
        
        return resized;
    }
}
