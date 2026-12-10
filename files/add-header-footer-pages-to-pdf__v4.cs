// Add Header and Footer Pages to PDF
//
// Demonstrates loading an existing PDF, adding two new pages, inserting a "Header" on the first
// page and a "Footer" on the second page, and saving the modified document.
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
        const string inputPath = "Sample41.pdf";
        const string outputPath = "SampleHeaderFooterDual.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ---- Add first page with "Header" ----
            Page headerPage = doc.Pages.Add(); // adds a new page at the end
            TextFragment header = new TextFragment("Header");
            header.TextState.FontSize = 24;
            header.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            headerPage.Paragraphs.Add(header); // insert the text into the page

            // ---- Add second page with "Footer" ----
            Page footerPage = doc.Pages.Add();
            TextFragment footer = new TextFragment("Footer");
            footer.TextState.FontSize = 24;
            footer.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            footerPage.Paragraphs.Add(footer);

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved: {outputPath}");
    }
}