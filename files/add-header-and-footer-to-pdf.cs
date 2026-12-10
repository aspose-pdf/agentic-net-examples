// Add Header and Footer to PDF
//
// Shows how to insert a header on the first page and a footer on the last page of a PDF document
// using Aspose.Pdf and then save the result.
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
        const string inputPath  = "InputG.pdf";
        const string outputPath = "HeaderFooter.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ----- Insert header on the first page -----
            Page firstPage = doc.Pages[1]; // 1‑based indexing
            TextFragment header = new TextFragment("Header Text")
            {
                // Optional styling
                TextState = { FontSize = 12, Font = FontRepository.FindFont("Arial"), ForegroundColor = Color.Black }
            };
            // Position near the top margin (y coordinate from bottom)
            double headerY = firstPage.PageInfo.Height - 20; // 20 points from top edge
            double headerX = 20; // left margin
            header.Position = new Position(headerX, headerY);
            firstPage.Paragraphs.Add(header);

            // ----- Insert footer on the last page -----
            Page lastPage = doc.Pages[doc.Pages.Count];
            TextFragment footer = new TextFragment("Footer Text")
            {
                TextState = { FontSize = 12, Font = FontRepository.FindFont("Arial"), ForegroundColor = Color.Black }
            };
            // Position near the bottom margin
            double footerY = 20; // 20 points from bottom edge
            double footerX = 20; // left margin
            footer.Position = new Position(footerX, footerY);
            lastPage.Paragraphs.Add(footer);

            // Save the modified PDF; the Document is still alive until Save completes
            doc.Save(outputPath);
        }

        Console.WriteLine($"Header and footer added. Saved as '{outputPath}'.");
    }
}