using SkiaSharp;
using Svg.Skia;

if (args.Length is < 2 or > 3)
{
    Console.Error.WriteLine("Usage: SvgToPng <input.svg> <output.png> [size]");
    return 2;
}

var input = Path.GetFullPath(args[0]);
var output = Path.GetFullPath(args[1]);
var size = args.Length == 3 && int.TryParse(args[2], out var parsed) && parsed > 0
    ? parsed
    : 512;

if (!File.Exists(input))
{
    Console.Error.WriteLine($"Input SVG not found: {input}");
    return 1;
}

using var svg = new SKSvg();
if (svg.Load(input) is null || svg.Picture is null)
{
    Console.Error.WriteLine($"Could not load SVG: {input}");
    return 1;
}

var bounds = svg.Picture.CullRect;
if (bounds.Width <= 0 || bounds.Height <= 0)
{
    Console.Error.WriteLine($"Invalid SVG bounds: {bounds}");
    return 1;
}

var scale = (float)size / Math.Max(bounds.Width, bounds.Height);
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
using var stream = File.Create(output);
svg.Picture.ToImage(
    stream,
    SKColors.Transparent,
    SKEncodedImageFormat.Png,
    100,
    scale,
    scale,
    SKColorType.Rgba8888,
    SKAlphaType.Premul,
    SKColorSpace.CreateSrgb());
Console.WriteLine($"{input} -> {output} ({size}x{size})");
return 0;
