// Add Two Pages with Text to PDF
//
// Shows how to load an existing PDF, add two new pages, insert a text fragment on each page, and
// save the modified document as a new file.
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
        const string inputPath = "Sample3.pdf";
        const string outputPath = "SampleTwoAdds.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; the using block ensures proper disposal.
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page and place the text "First Added".
            Page firstPage = doc.Pages.Add();
            TextFragment firstText = new TextFragment("First Added");
            firstPage.Paragraphs.Add(firstText);

            // Add the second new page and place the text "Second Added".
            Page secondPage = doc.Pages.Add();
            TextFragment secondText = new TextFragment("Second Added");
            secondPage.Paragraphs.Add(secondText);

            // Save the updated document as a new PDF file.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}