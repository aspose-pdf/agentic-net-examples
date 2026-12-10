// Add a New Page with Text to PDF
//
// Demonstrates how to load an existing PDF, append a blank page, place a text fragment on that
// page, and save the modified document using Aspose.Pdf for .NET.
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
        const string inputPath  = "InputA.pdf";
        const string outputPath = "ModifiedInputA.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment tf = new TextFragment("Added Content");

            // Optionally set text properties (font size, color, etc.)
            tf.TextState.FontSize = 12;
            tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the text fragment to the page's paragraph collection
            newPage.Paragraphs.Add(tf);

            // Save the modified document as a PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}