using System.Text.Json.Serialization;
using Microsoft.Extensions.Primitives;

namespace ImageEndpoint.Core;

public class ImageConversionInputArgs
{
    public ImageConversionInputArgs(
        string? sourceImageId,
        string? targetWidth,
        string? targetHeight,
        string conversionType, 
        string? targetFormat = null, 
        int? quality = 100,
        Stream? sourceStream = null
    )
    {
        if(quality is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(quality), quality, "Quality must be between 0 and 100");
        }

        if (sourceStream is null && string.IsNullOrWhiteSpace(sourceImageId))
        {
            throw new ArgumentException("Either sourceStream or sourceImageId must be provided.");
        }
        
        SourceImageId = sourceImageId;
        Width = targetWidth;
        Height = targetHeight;
        SourceStream = sourceStream;
        TargetFormat = targetFormat;
        Type = conversionType;
        Quality = quality;
    }
    
    public string? SourceImageId { get; }
    public Stream? SourceStream { get; }
    
    public string? Width { get; }
    
    public string? Height { get; }
    
    /// <summary>
    /// When null, the format will be the same as the source image
    /// </summary>
    public string? TargetFormat { get; private set; }
    
    public string Type { get; }

    public int? Quality { get; }
    
    [JsonIgnore]
    public string? Checksum { get; set; }
    
    public void SetTargetFormat(string format)
    {
        TargetFormat = format;
    }
}

public class ImageConversionArgs
{
    public ImageConversionArgs(ImageConversionInputArgs inputArgs) : this(
        inputArgs.SourceImageId,
        inputArgs.SourceStream,
        inputArgs.Width,
        inputArgs.Height,
        inputArgs.Type,
        inputArgs.TargetFormat ?? ImageConverterConsts.Formats.Avif,
        inputArgs.Quality
    )
    {
    }
    
    public ImageConversionArgs(
        string? sourceImageId,
        Stream? sourceStream,
        string? targetWidth,
        string? targetHeight,
        string conversionType, 
        string targetFormat, 
        int? quality = 100
    )
    {
        if(quality is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(quality), quality, "Quality must be between 0 and 100");
        }
        
        if (sourceStream is null && string.IsNullOrWhiteSpace(sourceImageId))
        {
            throw new ArgumentException("Either sourceStream or sourceImageId must be provided.");
        }
        
        SourceImageId = sourceImageId;
        SourceStream = sourceStream;
        Width = targetWidth;
        Height = targetHeight;
        TargetFormat = targetFormat;
        Type = conversionType;
        Quality = quality;
    }
    
    public string? SourceImageId { get; }
    public Stream? SourceStream { get; }
    
    public string? Width { get; }
    
    public string? Height { get; }
    
    public string TargetFormat { get; private set; }
    
    public string Type { get; }

    public int? Quality { get; }
    
    public static string ImageFileFormatToContentType(string format)
    {
        return format switch
        {
            ImageConverterConsts.Formats.Png => ImageConverterConsts.ContentTypes.Png,
            ImageConverterConsts.Formats.Jpeg => ImageConverterConsts.ContentTypes.Jpeg,
            ImageConverterConsts.Formats.WebP => ImageConverterConsts.ContentTypes.WebP,
            ImageConverterConsts.Formats.Avif => ImageConverterConsts.ContentTypes.Avif,
            _ => throw new ArgumentException("Invalid format", nameof(format))
        };
    }
    
}
