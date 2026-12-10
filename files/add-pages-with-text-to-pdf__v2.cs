// Add Pages with Text to PDF
//
// Shows how to load an existing PDF, add new pages, insert text fragments on each page, and save
// the modified document.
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
        const string inputPath = "InputO.pdf";
        const string outputPath = "TwoStepAdd.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page at the end of the document
            Page pageAfter = doc.Pages.Add();
            // Insert the text "Page After" on the newly added page
            pageAfter.Paragraphs.Add(new TextFragment("Page After"));

            // Add the second new page
            Page finalPage = doc.Pages.Add();
            // Insert the text "Final Page" on this page
            finalPage.Paragraphs.Add(new TextFragment("Final Page"));

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Two-step PDF created: {outputPath}");
    }
}