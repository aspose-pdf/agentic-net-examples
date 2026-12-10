// Insert Header and Footer into PDF
//
// Demonstrates loading a PDF, adding a header text fragment to the first page and a footer text
// fragment to the last page, then saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample8.pdf";
        const string outputPath = "SampleHeaderFooter.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ----- Insert header on the first page -----
            Page firstPage = doc.Pages[1]; // 1‑based indexing
            TextFragment header = new TextFragment("Header Text")
            {
                // Position near the top of the page
                Position = new Position(50, firstPage.PageInfo.Height - 50),
                // Optional styling
                TextState = { FontSize = 14, ForegroundColor = Aspose.Pdf.Color.DarkBlue }
            };
            firstPage.Paragraphs.Add(header);

            // ----- Insert footer on the last page -----
            Page lastPage = doc.Pages[doc.Pages.Count]; // last page
            TextFragment footer = new TextFragment("Footer Text")
            {
                // Position near the bottom of the page
                Position = new Position(50, 50),
                TextState = { FontSize = 12, ForegroundColor = Aspose.Pdf.Color.DarkGray }
            };
            lastPage.Paragraphs.Add(footer);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with header/footer to '{outputPath}'.");
    }
}