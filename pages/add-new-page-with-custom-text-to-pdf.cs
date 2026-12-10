// Add a New Page with Custom Text to PDF
//
// Shows how to open an existing PDF, add a blank page, insert a TextFragment containing custom
// text, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string customText = "Hello, Aspose.Pdf!";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF; the using block ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a TextFragment with the desired custom text
            TextFragment tf = new TextFragment(customText);

            // Optional: set font, size, and color
            tf.TextState.Font = FontRepository.FindFont("Arial");
            tf.TextState.FontSize = 12;
            tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the TextFragment to the page's paragraph collection
            newPage.Paragraphs.Add(tf);

            // Save the updated PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with new page: {outputPath}");
    }
}