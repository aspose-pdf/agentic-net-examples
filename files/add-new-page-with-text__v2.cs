// Add a New Page with Text to PDF
//
// The example opens an existing PDF, adds a blank page, inserts the text "Only Insert" at a
// specific position, and saves the result as a new file.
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
        const string inputPath = "Sample17.pdf";
        const string outputPath = "SampleOnlyInsert.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment tf = new TextFragment("Only Insert");

            // Position the text (optional; default is top-left)
            tf.Position = new Position(100, 700); // X=100, Y=700 points

            // Add the text fragment to the page
            newPage.Paragraphs.Add(tf);

            // Save the modified PDF to a new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}