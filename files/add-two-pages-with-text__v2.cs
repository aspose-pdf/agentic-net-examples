// Add Two Pages with Text to PDF
//
// Shows how to open an existing PDF, add two new pages, place a text fragment on each page, and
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
        const string inputPath = "Sample7.pdf";
        const string outputPath = "SampleTwoAdds.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Add first new page and insert text
            Page firstPage = doc.Pages.Add();
            TextFragment firstFragment = new TextFragment("First")
            {
                Position = new Position(100, 700) // optional positioning
            };
            firstPage.Paragraphs.Add(firstFragment);

            // Add second new page and insert text
            Page secondPage = doc.Pages.Add();
            TextFragment secondFragment = new TextFragment("Second")
            {
                Position = new Position(100, 700)
            };
            secondPage.Paragraphs.Add(secondFragment);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}