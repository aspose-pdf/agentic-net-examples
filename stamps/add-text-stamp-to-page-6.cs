// Add Text Stamp to Page 6 of a PDF
//
// Demonstrates loading a PDF, creating a TextStamp of size 200x100, placing it on page 6, and
// saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 6 exists (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 6)
                {
                    Console.Error.WriteLine("The document contains fewer than 6 pages.");
                    return;
                }

                // Create a TextStamp, set its size to 200x100 points
                TextStamp stamp = new TextStamp("Sample Text")
                {
                    Width = 200,
                    Height = 100,
                    // Optional: position the stamp at the center of the page
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center
                };

                // Add the stamp to page 6
                Page page = doc.Pages[6];
                page.AddStamp(stamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}