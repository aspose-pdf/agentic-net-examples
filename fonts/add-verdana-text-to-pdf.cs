// Add Verdana Text to PDF
//
// Shows how to create a PDF, add a page, insert a TextFragment, set its font to Verdana, and save
// the document.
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
        const string outputPath = "VerdanaText.pdf";

        // Create a new PDF document and ensure it is disposed properly
        using (Document doc = new Document())
        {
            // Add a single page to the document
            Page page = doc.Pages.Add();

            // Create a TextFragment with the desired text
            TextFragment textFragment = new TextFragment("Sample text in Verdana font.");

            // Set the font to Verdana
            textFragment.TextState.Font = FontRepository.FindFont("Verdana");
            // Optional: set font size and color
            textFragment.TextState.FontSize = 12;
            textFragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the TextFragment to the page's paragraph collection
            page.Paragraphs.Add(textFragment);

            // Save the document as VerdanaText.pdf
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF successfully saved to '{outputPath}'.");
    }
}