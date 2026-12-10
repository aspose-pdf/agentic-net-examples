// Sanitize PDF by Removing Metadata and Converting Pages to Images
//
// Loads a PDF, removes all document and XMP metadata, rasterizes each page to a 150 DPI PNG image,
// clears annotations, and saves the sanitized PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sanitized_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // 1. Remove existing metadata (covers document info and XMP metadata)
            doc.RemoveMetadata();

            // 2. Rasterize each page to an image at 150 DPI and replace the page content with that image
            //    This mimics the old OptimizationOptions.ConvertPagesToImages behaviour.
            int pageCount = doc.Pages.Count;
            for (int i = 1; i <= pageCount; i++)
            {
                Page page = doc.Pages[i];

                // Render the current page to a PNG image in memory
                using (var imageStream = new MemoryStream())
                {
                    var pngDevice = new PngDevice(new Resolution(150));
                    pngDevice.Process(page, imageStream);
                    imageStream.Position = 0;

                    // Clear existing page content and add the rasterized image
                    page.Paragraphs.Clear();
                    var img = new Image { ImageStream = imageStream };
                    page.Paragraphs.Add(img);
                }
            }

            // 3. Basic sanitization: clear all annotations (hidden data) from each page
            foreach (Page page in doc.Pages)
            {
                page.Annotations.Clear();
            }

            // 4. Save the resulting PDF (extension determines PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
