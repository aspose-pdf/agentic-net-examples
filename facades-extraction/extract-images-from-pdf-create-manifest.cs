// Extract Images from PDF and Generate an Image Manifest
//
// Demonstrates how to use Aspose.Pdf's PdfExtractor to pull all images from a PDF, save them with
// proper extensions, and create a manifest file listing each image's format.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;               // needed for Image and ImageFormat
using System.Drawing.Imaging;      // needed for ImageFormat detection
using Aspose.Pdf.Facades;          // PdfExtractor resides here

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string outputDir  = "ExtractedImages";
        const string manifest   = "ImageManifest.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF
            extractor.BindPdf(inputPdf);

            // Enable image extraction (extract images defined in resources)
            // Note: ExtractImageMode property is not available in the referenced Aspose.Pdf version.
            // The default behavior extracts all images, so we simply call ExtractImage().
            extractor.ExtractImage();

            using (StreamWriter manifestWriter = new StreamWriter(manifest, false))
            {
                int imageIndex = 1;
                // Iterate over all extracted images using the iterator pattern
                while (extractor.HasNextImage())
                {
                    // Get the raw image bytes into a memory stream (preserves original format)
                    using (MemoryStream rawStream = new MemoryStream())
                    {
                        extractor.GetNextImage(rawStream);
                        rawStream.Position = 0;

                        // Load the image to discover its format
                        using (Image img = Image.FromStream(rawStream))
                        {
                            string formatName = img.RawFormat.ToString().ToLowerInvariant();
                            string extension   = GetExtensionFromFormat(formatName);
                            string finalPath    = Path.Combine(outputDir, $"image_{imageIndex}{extension}");

                            // Write the raw bytes to the correctly‑named file
                            rawStream.Position = 0; // reset before copying
                            using (FileStream fs = new FileStream(finalPath, FileMode.Create, FileAccess.Write))
                            {
                                rawStream.CopyTo(fs);
                            }

                            // Record the image in the manifest
                            manifestWriter.WriteLine($"Image {imageIndex}: {formatName} ({extension})");
                        }
                    }
                    imageIndex++;
                }
            }

            Console.WriteLine($"Images extracted to '{outputDir}'.");
            Console.WriteLine($"Manifest written to '{manifest}'.");
        }
    }

    // Helper to map ImageFormat string to a typical file extension
    static string GetExtensionFromFormat(string format)
    {
        switch (format)
        {
            case "jpeg":
            case "jpg":
                return ".jpg";
            case "png":
                return ".png";
            case "gif":
                return ".gif";
            case "tiff":
                return ".tif";
            case "bmp":
                return ".bmp";
            case "ico":
                return ".ico";
            default:
                return ".bin";
        }
    }
}
