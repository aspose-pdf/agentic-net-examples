// Extract Images from PDF and Save as PNG
//
// Shows how to loop through PDF pages, retrieve embedded XImage objects from page resources, and
// save each image to a PNG file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // retained for reference only

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Document must be wrapped in a using block (lifecycle rule)
        using (Document doc = new Document(inputPdf))
        {
            // Pages are 1‑based (global rule)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // -----------------------------------------------------------------
                // Image extraction – Aspose.Pdf does not expose an XObjects namespace.
                // Images are available via page.Resources.Images (XImageCollection).
                // Each XImage can be saved directly using its Save method.
                // -----------------------------------------------------------------
                foreach (XImage xImg in page.Resources.Images)
                {
                    // Build a unique file name per page and image name
                    string outPath = Path.Combine(
                        outputFolder,
                        $"page{pageIndex}_{xImg.Name}.png");

                    // XImage.Save expects a Stream, not a file path.
                    // Create the file stream, save the image, and let the using block close it.
                    using (FileStream fs = File.Create(outPath))
                    {
                        xImg.Save(fs);
                    }

                    Console.WriteLine($"Saved image: {outPath}");
                }
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}
