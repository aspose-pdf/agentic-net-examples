// Add Auto-Adjusting Text Stamp to PDF Page
//
// Loads a PDF, creates a TextStamp with AutoAdjustFontSizeToFitStampRectangle enabled and a base
// font size of 12, centers it on page 5, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing).
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document does not contain page 5.");
                return;
            }

            // Create a TextStamp with the desired text.
            TextStamp stamp = new TextStamp("Sample Text");

            // Enable automatic font size adjustment to fit the stamp rectangle.
            stamp.AutoAdjustFontSizeToFitStampRectangle = true;

            // Set the base font size via TextState (FontSize on TextStamp is read‑only).
            stamp.TextState.FontSize = 12;

            // Optionally position the stamp; here we center it on the page.
            stamp.HorizontalAlignment = HorizontalAlignment.Center;
            stamp.VerticalAlignment   = VerticalAlignment.Center;

            // Add the stamp to page 5.
            Page page = doc.Pages[5];
            page.AddStamp(stamp);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
