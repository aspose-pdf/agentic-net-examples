// Add a New Page with Text to an Existing PDF
//
// Demonstrates loading an existing PDF, appending a blank page, inserting a text fragment, and
// saving the result as a new file using Aspose.Pdf.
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
        const string inputPath = "Sample23.pdf";
        const string outputPath = "SampleNewContent.pdf";

        // Verify the source PDF exists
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
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired content
                TextFragment tf = new TextFragment("New Content");

                // Add the text fragment to the page's paragraph collection
                newPage.Paragraphs.Add(tf);

                // Save the modified document as a PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Document saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}