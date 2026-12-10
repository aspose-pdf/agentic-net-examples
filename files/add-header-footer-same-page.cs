// Insert Header and Footer on Same PDF Page
//
// Demonstrates loading an existing PDF, adding a new page, and placing a header and a footer text
// fragment on that page using Aspose.Pdf.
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
        const string inputPath  = "Sample48.pdf";
        const string outputPath = "SampleHeaderFooterSame.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // ----- Insert Header -----
            TextFragment header = new TextFragment("Header");
            // Position near the top of the page (coordinates are in points, origin at bottom‑left)
            header.Position = new Position(50, 800);
            header.TextState.FontSize = 14;
            header.TextState.FontStyle = FontStyles.Bold;
            header.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            newPage.Paragraphs.Add(header);

            // ----- Insert Footer -----
            TextFragment footer = new TextFragment("Footer");
            // Position near the bottom of the page
            footer.Position = new Position(50, 50);
            footer.TextState.FontSize = 12;
            footer.TextState.ForegroundColor = Aspose.Pdf.Color.Gray;
            newPage.Paragraphs.Add(footer);

            // Save the modified PDF to the specified output file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}