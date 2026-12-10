// Add Two Pages and Insert Text into PDF
//
// Shows how to load an existing PDF, add two new pages, place a text fragment on the first added
// page, and save the modified document.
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
        const string inputPath  = "InputT.pdf";
        const string outputPath = "SingleExtra.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the first extra page
            Page extraPage1 = doc.Pages.Add();

            // Insert the text "First Extra" on the newly added page
            TextFragment tf = new TextFragment("First Extra");
            // Position the text near the top-left corner (optional)
            tf.Position = new Position(50, 750);
            extraPage1.Paragraphs.Add(tf);

            // Add the second extra page (no content required)
            doc.Pages.Add();

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}