// Add Header and Footer Pages to PDF
//
// Demonstrates how to open an existing PDF, add two new pages, insert a header on the first added
// page and a footer on the second, and save the result.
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
        const string inputPath  = "Sample38.pdf";
        const string outputPath = "SampleHeaderFooterTwo.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add first new page and insert a header
            Page headerPage = doc.Pages.Add(); // adds a new page at the end
            TextFragment header = new TextFragment("Header");
            // Position the header near the top of the page (optional)
            header.Position = new Position(50, 800);
            headerPage.Paragraphs.Add(header);

            // Add second new page and insert a footer
            Page footerPage = doc.Pages.Add();
            TextFragment footer = new TextFragment("Footer");
            // Position the footer near the bottom of the page (optional)
            footer.Position = new Position(50, 50);
            footerPage.Paragraphs.Add(footer);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with header/footer to '{outputPath}'.");
    }
}