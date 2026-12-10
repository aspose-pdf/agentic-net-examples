// Add a Page with Text to a PDF Using MemoryStream
//
// Loads an existing PDF into a MemoryStream, adds a new blank page, inserts the text "Streamed
// Content", and saves the modified document as a new PDF file.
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
        const string inputPath = "Sample64.pdf";
        const string outputPath = "StreamedContent.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF into a MemoryStream
        using (FileStream fileStream = File.OpenRead(inputPath))
        using (MemoryStream memoryStream = new MemoryStream())
        {
            fileStream.CopyTo(memoryStream);
            memoryStream.Position = 0; // reset to beginning

            // Open the document from the stream
            using (Document doc = new Document(memoryStream))
            {
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired content
                TextFragment text = new TextFragment("Streamed Content");
                text.TextState.FontSize = 12;
                text.TextState.ForegroundColor = Aspose.Pdf.Color.Black; // fully qualified to avoid ambiguity

                // Add the text fragment to the new page
                newPage.Paragraphs.Add(text);

                // Save the modified PDF
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"Saved streamed PDF to '{outputPath}'.");
    }
}