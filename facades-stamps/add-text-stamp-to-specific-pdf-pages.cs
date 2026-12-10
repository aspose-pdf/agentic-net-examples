// Add Text Stamp to Specific PDF Pages
//
// Demonstrates loading a PDF, creating a semi‑transparent red text stamp, applying it to pages 2
// and 5, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "report.pdf";
        const string outputPath = "result.pdf";
        const string stampText = "Confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF into a Document.
            using var doc = new Document(inputPath);

            // Create and configure the TextStamp.
            var textStamp = new TextStamp(stampText)
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Top,
                Background = true,
                Opacity    = 0.5f
            };
            textStamp.TextState.Font = FontRepository.FindFont("Arial");
            textStamp.TextState.FontSize = 24;
            textStamp.TextState.ForegroundColor = Color.FromRgb(1, 0, 0); // red

            // Apply the stamp to pages 2 and 5 (pages are 1‑based).
            int[] targetPages = { 2, 5 };
            foreach (int pageNum in targetPages)
            {
                if (pageNum <= doc.Pages.Count)
                {
                    doc.Pages[pageNum].AddStamp(textStamp);
                }
            }

            // Save the modified PDF.
            doc.Save(outputPath);
            Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
