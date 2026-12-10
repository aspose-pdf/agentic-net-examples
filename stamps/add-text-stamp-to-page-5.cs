// Add Text Stamp to a Specific PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp, positioning it at (50,50) on page 5, and saving
// the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for TextStamp

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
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
                // Ensure the document has at least 5 pages
                if (doc.Pages.Count < 5)
                {
                    Console.Error.WriteLine("The document has fewer than 5 pages.");
                    return;
                }

                // Create a TextStamp and set its origin to (50,50)
                TextStamp stamp = new TextStamp("Sample Text")
                {
                    // XIndent/YIndent define the lower‑left corner of the stamp
                    XIndent = 50,
                    YIndent = 50,
                    // Optional: set alignment if needed
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment   = VerticalAlignment.Bottom
                };

                // Add the stamp to page 5 (pages are 1‑based)
                Page page = doc.Pages[5];
                page.AddStamp(stamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}