// Add Image Stamp to PDF Page 4
//
// Demonstrates loading a PDF, creating an ImageStamp with alternative text, quality, and opacity
// settings, applying it to page 4, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for ImageStamp

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampImage = "stamp.png"; // path to the image used for the stamp

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 4 pages
                if (doc.Pages.Count < 4)
                {
                    Console.Error.WriteLine("The document does not contain page 4.");
                    return;
                }

                // Create an ImageStamp from the image file
                ImageStamp imgStamp = new ImageStamp(stampImage)
                {
                    // Set the required properties
                    AlternativeText = "Confidential",
                    Quality         = 70,      // JPEG quality (0‑100)
                    Opacity         = 0.6      // 60% opacity
                };

                // Add the stamp to page 4 (Aspose.Pdf uses 1‑based indexing)
                Page page = doc.Pages[4];
                page.AddStamp(imgStamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with image stamp to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}