// Add Two Pages with Text to an Existing PDF
//
// Shows how to load a PDF, add two new pages, place a text fragment on each page, and save the
// modified document.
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
        const string inputPath = "Sample26.pdf";
        const string outputPath = "SampleTwoAddsContent.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page
            Page firstNewPage = doc.Pages.Add();

            // Create a text fragment for the first page
            TextFragment tf1 = new TextFragment("First Add");
            // Position the text (optional, defaults to top-left)
            tf1.Position = new Position(100, 700);
            // Add the text fragment to the page
            firstNewPage.Paragraphs.Add(tf1);

            // Add the second new page
            Page secondNewPage = doc.Pages.Add();

            // Create a text fragment for the second page
            TextFragment tf2 = new TextFragment("Second Add");
            tf2.Position = new Position(100, 700);
            secondNewPage.Paragraphs.Add(tf2);

            // Save the modified PDF to the specified output file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}