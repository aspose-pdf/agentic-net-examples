// Add Extra Pages and Text to PDF
//
// Demonstrates how to open an existing PDF, append new pages, place a text fragment on the first
// added page, and save the result as a new file using Aspose.Pdf for .NET.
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
        const string inputPath  = "Sample16.pdf";
        const string outputPath = "SampleSingleExtra.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add two new pages at the end of the document
            Page firstExtraPage  = doc.Pages.Add(); // first added page
            Page secondExtraPage = doc.Pages.Add(); // second added page (unused in this task)

            // Insert the text "First Extra" on the first added page
            TextFragment fragment = new TextFragment("First Extra");
            // Optional: set position, font size, color, etc.
            // fragment.Position = new Position(100, 700);
            // fragment.TextState.FontSize = 14;
            // fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            firstExtraPage.Paragraphs.Add(fragment);

            // Save the modified PDF to the specified output file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}