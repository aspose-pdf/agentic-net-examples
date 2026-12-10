// Add Two Extra Pages with Text to PDF
//
// Demonstrates loading an existing PDF, appending two new pages, inserting a text fragment on each
// page, and saving the result as a new document.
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
        const string inputPath = "InputW.pdf";
        const string outputPath = "InputWDouble.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; using ensures deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the first extra page and insert text
            Page firstExtraPage = doc.Pages.Add();
            TextFragment firstText = new TextFragment("First Extra")
            {
                Position = new Position(100, 700) // optional positioning
            };
            firstExtraPage.Paragraphs.Add(firstText);

            // Add the second extra page and insert text
            Page secondExtraPage = doc.Pages.Add();
            TextFragment secondText = new TextFragment("Second Extra")
            {
                Position = new Position(100, 700)
            };
            secondExtraPage.Paragraphs.Add(secondText);

            // Save the modified document as a new PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved double-length PDF to '{outputPath}'.");
    }
}