// Add Two Pages with Text to PDF
//
// Shows how to load an existing PDF, append two new pages, insert simple text on each page, and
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
        const string inputPath = "Sample21.pdf";
        const string outputPath = "SampleTwoInserts.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page at the end of the document
            Page firstNewPage = doc.Pages.Add();
            // Insert the text "First" on this page
            TextFragment firstFragment = new TextFragment("First");
            firstNewPage.Paragraphs.Add(firstFragment);

            // Add the second new page
            Page secondNewPage = doc.Pages.Add();
            // Insert the text "Second" on this page
            TextFragment secondFragment = new TextFragment("Second");
            secondNewPage.Paragraphs.Add(secondFragment);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}