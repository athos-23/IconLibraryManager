using SkiaSharp;
using Svg.Skia;
using System;
using System.Collections.Generic;
using System.IO;

namespace IconLibraryManager.Services
{
    public static class IconConverter
    {
        public static bool ConvertToMultiResolutionIco(string inputPath, string outputIcoPath, out List<int> resolutions, out bool hasTransparency)
        {
            resolutions = new List<int>();
            hasTransparency = false;
            int[] targetSizes = { 16, 24, 32, 48, 64, 128, 256 };

            try
            {
                using SKBitmap? sourceBitmap = LoadSourceBitmap(inputPath, out hasTransparency);
                if (sourceBitmap == null) return false;

                List<byte[]> encodedImages = new();
                foreach (var size in targetSizes)
                {
                    using SKBitmap resized = ResizeBitmap(sourceBitmap, size, size);
                    using SKImage image = SKImage.FromBitmap(resized);
                    using SKData encoded = image.Encode(SKEncodedImageFormat.Png, 100);
                    
                    encodedImages.Add(encoded.ToArray());
                    resolutions.Add(size);
                }

                WriteIcoFile(outputIcoPath, encodedImages, targetSizes);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static SKBitmap? LoadSourceBitmap(string path, out bool hasTransparency)
        {
            hasTransparency = false;
            string ext = Path.GetExtension(path).ToLowerInvariant();

            if (ext == ".svg")
            {
                var svg = new Svg.Skia.SvgSvg();
                if (svg.Load(path) is not null && svg.Picture is not null)
                {
                    var bounds = svg.Picture.CullRect;
                    int w = (int)(bounds.Width > 0 ? bounds.Width : 256);
                    int h = (int)(bounds.Height > 0 ? bounds.Height : 256);
                    
                    var surface = SKSurface.Create(new SKImageInfo(w, h, SKColorType.Bgra8888, SKAlphaType.Premul));
                    if (surface != null)
                    {
                        var canvas = surface.Canvas;
                        canvas.Clear(SKColors.Transparent);
                        canvas.DrawPicture(svg.Picture);
                        canvas.Flush();
                        
                        hasTransparency = true;
                        SKImage img = surface.Snapshot();
                        return SKBitmap.FromImage(img);
                    }
                }
                return null;
            }
            else
            {
                SKBitmap bitmap = SKBitmap.Decode(path);
                if (bitmap != null)
                {
                    hasTransparency = CheckTransparency(bitmap);
                    return bitmap;
                }
                return null;
            }
        }

        private static bool CheckTransparency(SKBitmap bitmap)
        {
            for (int x = 0; x < bitmap.Width; x += Math.Max(1, bitmap.Width / 32))
            {
                for (int y = 0; y < bitmap.Height; y += Math.Max(1, bitmap.Height / 32))
                {
                    if (bitmap.GetPixel(x, y).Alpha < 255) return true;
                }
            }
            return false;
        }

        private static SKBitmap ResizeBitmap(SKBitmap origin, int width, int height)
        {
            var info = new SKImageInfo(width, height, origin.ColorType, origin.AlphaType);
            SKBitmap result = new(info);
            origin.ScalePixels(result, SKFilterQuality.High);
            return result;
        }

        private static void WriteIcoFile(string outputPath, List<byte[]> images, int[] sizes)
        {
            using FileStream fs = new(outputPath, FileMode.Create, FileAccess.Write);
            using BinaryWriter bw = new(fs);

            // ICO Header
            bw.Write((short)0); // Reserved
            bw.Write((short)1); // Image Type (1 = ICO)
            bw.Write((short)images.Count); // Number of images

            int offset = 6 + (16 * images.Count);

            for (int i = 0; i < images.Count; i++)
            {
                byte width = (byte)(sizes[i] == 256 ? 0 : sizes[i]);
                byte height = (byte)(sizes[i] == 256 ? 0 : sizes[i]);

                bw.Write(width);
                bw.Write(height);
                bw.Write((byte)0); // Color palette
                bw.Write((byte)0); // Reserved
                bw.Write((short)1); // Color planes
                bw.Write((short)32); // Bits per pixel
                bw.Write(images[i].Length); // Image size in bytes
                bw.Write(offset); // Offset to image data

                offset += images[i].Length;
            }

            for (int i = 0; i < images.Count; i++)
            {
                bw.Write(images[i]);
            }
        }
    }
}