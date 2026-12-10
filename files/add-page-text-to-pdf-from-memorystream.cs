// Add a Page and Text to PDF from MemoryStream
//
// Demonstrates loading a PDF from a MemoryStream, appending a new blank page, inserting a text
// fragment, and saving the result to a new file using Aspose.Pdf.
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
        // Path to the source PDF file
        const string sourcePath = "Sample50.pdf";
        // Path for the output PDF file
        const string outputPath = "StreamAdded.pdf";

        // Ensure the source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the PDF into a MemoryStream
        byte[] pdfBytes = File.ReadAllBytes(sourcePath);
        using (MemoryStream ms = new MemoryStream(pdfBytes))
        {
            // Open the PDF document from the stream
            using (Document doc = new Document(ms))
            {
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired content
                TextFragment tf = new TextFragment("Stream Page")
                {
                    // Position the text near the top-left corner of the page
                    Position = new Position(100, 700)
                };

                // Add the text fragment to the page's paragraphs collection
                newPage.Paragraphs.Add(tf);

                // Save the modified document to a file
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}