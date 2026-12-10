// Add Centered Text Stamp to PDF Page 5
//
// Demonstrates loading a PDF, creating a TextStamp with centered alignment, Tahoma font size 20,
// adding it to page 5, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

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

        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp with desired properties
            TextStamp stamp = new TextStamp("Sample Stamp")
            {
                HorizontalAlignment = HorizontalAlignment.Center
            };

            // Set font and size via TextState (Font and FontSize on TextStamp are read‑only)
            stamp.TextState.Font = FontRepository.FindFont("Tahoma");
            stamp.TextState.FontSize = 20;

            // Ensure the document has at least 5 pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Add the stamp to page 5 (1‑based indexing)
            doc.Pages[5].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Text stamp added to page 5 and saved as '{outputPath}'.");
    }
}
