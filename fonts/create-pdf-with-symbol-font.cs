// Create PDF with Symbol Font Text
//
// Shows how to create a PDF document, add a page, set the built‑in Symbol font for a TextFragment,
// and save the file as SymbolText.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "SymbolText.pdf";

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment text = new TextFragment("Hello, Symbol font!");

            // Set the font to Symbol (built‑in font)
            text.TextState.Font = FontRepository.FindFont("Symbol");
            text.TextState.FontSize = 12;
            text.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the text fragment to the page's paragraph collection
            page.Paragraphs.Add(text);

            // Save the document as a PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}