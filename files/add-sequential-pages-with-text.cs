// Add Sequential Pages with Text to PDF
//
// Shows how to open an existing PDF, add two new pages one after another, place a text fragment on
// each page, and save the modified document.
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
        const string inputPath  = "InputE.pdf";
        const string outputPath = "SequentialAdds.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add first new page (pages are 1‑based)
            Page firstPage = doc.Pages.Add();

            // Insert text "First Added" on the first new page
            TextFragment firstText = new TextFragment("First Added");
            firstPage.Paragraphs.Add(firstText);

            // Add second new page
            Page secondPage = doc.Pages.Add();

            // Insert text "Second Added" on the second new page
            TextFragment secondText = new TextFragment("Second Added");
            secondPage.Paragraphs.Add(secondText);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}