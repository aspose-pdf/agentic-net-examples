// Convert PDF Pages to PNG Images Preserving Original Size
//
// Shows how to load a PDF with Aspose.Pdf, set each page's dimensions to its original size, and
// render each page to a PNG file using a PngDevice.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputFolder = "output_images";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Create a PNG device once. Devices are not IDisposable, so no using block.
            var pngDevice = new PngDevice(new Resolution(300))
            {
                TransparentBackground = true // optional, keeps background transparent
            };

            // Aspose.Pdf uses 1‑based page indexing (see global rule)
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                Page page = pdfDoc.Pages[i];

                // Explicitly set the page size to its original dimensions.
                page.PageInfo.Width = page.MediaBox.URX - page.MediaBox.LLX;
                page.PageInfo.Height = page.MediaBox.URY - page.MediaBox.LLY;

                string outputPath = Path.Combine(outputFolder, $"page_{i}.png");

                // Save each page as a separate PNG file. Dispose only the stream.
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    pngDevice.Process(page, imageStream);
                }
            }
        }

        Console.WriteLine($"PDF pages have been converted to PNG images in '{outputFolder}'.");
    }
}
