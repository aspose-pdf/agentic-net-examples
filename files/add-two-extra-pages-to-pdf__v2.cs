// Add Two Extra Pages with Text to PDF
//
// Demonstrates loading an existing PDF, appending two new pages, inserting a text fragment on each
// page, and saving the result as a new PDF file.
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
        const string inputPath = "InputL.pdf";
        const string outputPath = "DoubleExtras.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the existing PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Add the first extra page at the end of the document
                Page firstExtra = doc.Pages.Add();

                // Create a text fragment for the first page
                TextFragment tf1 = new TextFragment("First Extra");
                // Position the text near the top-left corner
                tf1.Position = new Position(100, 700);
                // Add the text fragment to the page's paragraph collection
                firstExtra.Paragraphs.Add(tf1);

                // Add the second extra page
                Page secondExtra = doc.Pages.Add();

                // Create a text fragment for the second page
                TextFragment tf2 = new TextFragment("Second Extra");
                tf2.Position = new Position(100, 700);
                secondExtra.Paragraphs.Add(tf2);

                // Save the modified document as a PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Saved double extra PDF to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}