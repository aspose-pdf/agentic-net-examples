// Add Two Pages with Text to PDF
//
// Shows how to load an existing PDF, add two new pages, place a line of text on each new page, and
// save the modified document.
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
        const string inputPath  = "Sample42.pdf";
        const string outputPath = "SampleTwoLines.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add first new page (Pages are 1‑based, Add returns the created Page)
            Page firstPage = doc.Pages.Add();

            // Insert "First Line" text on the first added page
            TextFragment firstLine = new TextFragment("First Line");
            firstPage.Paragraphs.Add(firstLine);

            // Add second new page
            Page secondPage = doc.Pages.Add();

            // Insert "Second Line" text on the second added page
            TextFragment secondLine = new TextFragment("Second Line");
            secondPage.Paragraphs.Add(secondLine);

            // Save the modified document to the desired output file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}