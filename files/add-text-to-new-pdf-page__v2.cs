// Add Text to a New PDF Page
//
// Loads an existing PDF, adds a blank page, inserts the text "Only Text" on that page, and saves
// the result as a new PDF file.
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
        const string inputPath = "InputU.pdf";
        const string outputPath = "OnlyText.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; the using block ensures proper disposal.
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document.
            Page newPage = doc.Pages.Add();

            // Create a text fragment containing the desired text.
            TextFragment tf = new TextFragment("Only Text");

            // Add the text fragment to the page's paragraph collection.
            newPage.Paragraphs.Add(tf);

            // Save the modified document as a PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Created '{outputPath}' with an added page and text.");
    }
}