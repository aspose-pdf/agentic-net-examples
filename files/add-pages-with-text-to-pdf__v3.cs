// Add Pages with Text to Existing PDF
//
// Loads an existing PDF, adds two new pages, inserts text on each page, and saves the result as a
// new document.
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
        const string inputPath  = "InputS.pdf";
        const string outputPath = "MiddleAndEnd.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new page after the existing pages
            Page middlePage = doc.Pages.Add();

            // Insert "Middle Text" on the newly added page
            TextFragment middleFragment = new TextFragment("Middle Text")
            {
                // Use Aspose.Pdf.Color for cross‑platform compatibility
                TextState = { ForegroundColor = Aspose.Pdf.Color.Black }
            };
            middlePage.Paragraphs.Add(middleFragment);

            // Add another page at the end
            Page endPage = doc.Pages.Add();

            // Insert "End Text" on the second new page
            TextFragment endFragment = new TextFragment("End Text")
            {
                TextState = { ForegroundColor = Aspose.Pdf.Color.Black }
            };
            endPage.Paragraphs.Add(endFragment);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}