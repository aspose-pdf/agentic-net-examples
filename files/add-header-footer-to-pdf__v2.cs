// Insert Header and Footer into PDF
//
// Demonstrates how to load a PDF, add a header text fragment to the first page and a footer text
// fragment to the last page, then save the modified document.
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
        const string inputPath = "Sample22.pdf";
        const string outputPath = "SampleHeaderFooterSimple.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ----- Insert Header on the first page -----
            // Aspose.Pdf uses 1‑based page indexing
            Page firstPage = doc.Pages[1];

            TextFragment header = new TextFragment("Header");
            // Position near the top of the page (y coordinate from bottom)
            header.Position = new Position(0, firstPage.PageInfo.Height - 20);
            header.TextState.FontSize = 12;
            header.TextState.FontStyle = FontStyles.Bold;

            firstPage.Paragraphs.Add(header);

            // ----- Insert Footer on the last page -----
            int lastPageNumber = doc.Pages.Count;
            Page lastPage = doc.Pages[lastPageNumber];

            TextFragment footer = new TextFragment("Footer");
            // Position near the bottom of the page
            footer.Position = new Position(0, 20);
            footer.TextState.FontSize = 12;
            footer.TextState.FontStyle = FontStyles.Bold;

            lastPage.Paragraphs.Add(footer);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved file: {outputPath}");
    }
}