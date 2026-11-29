using AkmCRM.Application.Common;
using Microsoft.AspNetCore.Http;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using SkiaSharp;

namespace AkmCRM.Infrastructure;

public class LocalFileStorage(string root) : IFileStorage
{
    private const long MaxBytes = 10 * 1024 * 1024;
    private const int MaxPixels = 60_000_000;
    private readonly string _root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));

    public async Task<string> SaveImageAsync(IFormFile file, string folder, int maxWidth, int maxHeight, CancellationToken cancellationToken)
    {
        byte[] content = await ReadAsync(file, cancellationToken);
        if (!IsImage(content))
            throw new BusinessException("Yalnızca .jpg, .jpeg ve .png uzantılı görseller yüklenebilir.");
        return await WriteAsync(Resize(content, maxWidth, maxHeight), folder, ".jpg", cancellationToken);
    }

    public async Task<string> SaveDocumentAsync(IFormFile file, string folder, CancellationToken cancellationToken)
    {
        byte[] content = await ReadAsync(file, cancellationToken);
        if (content.AsSpan().StartsWith("%PDF-"u8))
            return await WriteAsync(content, folder, ".pdf", cancellationToken);
        if (IsImage(content))
            return await WriteAsync(Resize(content, 2000, 2000), folder, ".jpg", cancellationToken);
        throw new BusinessException("Yalnızca .jpg, .jpeg, .png ve .pdf uzantılı dosyalar yüklenebilir.");
    }

    public void Delete(string folder, string? fileName)
    {
        if (!string.IsNullOrEmpty(fileName) && Resolve($"{folder}/{fileName}") is { } path)
            File.Delete(path);
    }

    public string? Resolve(string relativePath)
    {
        string path = Path.GetFullPath(Path.Combine(_root, relativePath));
        bool inside = path.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        return inside && File.Exists(path) ? path : null;
    }

    private static async Task<byte[]> ReadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length is 0 or >= MaxBytes)
            throw new BusinessException("10 MB'dan küçük bir dosya yüklemelisiniz.");
        using MemoryStream stream = new();
        await file.CopyToAsync(stream, cancellationToken);
        return stream.ToArray();
    }

    private async Task<string> WriteAsync(byte[] content, string folder, string extension, CancellationToken cancellationToken)
    {
        string directory = Path.Combine(_root, folder);
        Directory.CreateDirectory(directory);
        string fileName = Guid.NewGuid().ToString("N") + extension;
        await File.WriteAllBytesAsync(Path.Combine(directory, fileName), content, cancellationToken);
        return fileName;
    }

    private static bool IsImage(ReadOnlySpan<byte> content) =>
        content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) || content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]);

    private static byte[] Resize(byte[] content, int maxWidth, int maxHeight)
    {
        using SKData data = SKData.CreateCopy(content);
        using SKCodec? codec = SKCodec.Create(data);
        if (codec is null || (long)codec.Info.Width * codec.Info.Height > MaxPixels)
            throw new BusinessException("Görsel okunamadı veya çözünürlüğü çok yüksek.");
        using SKBitmap? decoded = SKBitmap.Decode(codec);
        if (decoded is null)
            throw new BusinessException("Görsel okunamadı.");

        // Telefon fotoğraflarında EXIF yönünü uygula.
        int degrees = codec.EncodedOrigin switch
        {
            SKEncodedOrigin.RightTop => 90,
            SKEncodedOrigin.BottomRight => 180,
            SKEncodedOrigin.LeftBottom => 270,
            _ => 0,
        };
        bool swap = degrees is 90 or 270;
        int sourceWidth = swap ? decoded.Height : decoded.Width;
        int sourceHeight = swap ? decoded.Width : decoded.Height;
        float ratio = Math.Min(1f, Math.Min((float)maxWidth / sourceWidth, (float)maxHeight / sourceHeight));
        int width = Math.Max(1, (int)(sourceWidth * ratio));
        int height = Math.Max(1, (int)(sourceHeight * ratio));

        using SKSurface surface = SKSurface.Create(new SKImageInfo(width, height));
        SKCanvas canvas = surface.Canvas;
        canvas.Clear(SKColors.White);
        canvas.Translate(width / 2f, height / 2f);
        canvas.RotateDegrees(degrees);
        float drawWidth = decoded.Width * ratio;
        float drawHeight = decoded.Height * ratio;
        using SKImage source = SKImage.FromBitmap(decoded);
        canvas.DrawImage(
            source,
            new SKRect(-drawWidth / 2, -drawHeight / 2, drawWidth / 2, drawHeight / 2),
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear)
        );
        using SKImage image = surface.Snapshot();
        using SKData encoded = image.Encode(SKEncodedImageFormat.Jpeg, 88);
        return encoded.ToArray();
    }
}
