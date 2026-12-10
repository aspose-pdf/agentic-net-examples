// Add a New Page with Text to an Existing PDF
//
// Shows how to load an existing PDF, add a blank page, insert a TextFragment containing "Additional
// Text", and save the modified document.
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
        const string inputPath  = "Sample46.pdf";
        const string outputPath = "SampleAdditionalText.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page to the document
            Page newPage = doc.Pages.Add();

            // Create a TextFragment with the desired text
            TextFragment fragment = new TextFragment("Additional Text");

            // Add the TextFragment to the page's paragraph collection
            newPage.Paragraphs.Add(fragment);

            // Save the modified document as a PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}