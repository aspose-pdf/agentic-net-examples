// Insert Text into PDF via MemoryStream
//
// Demonstrates loading a PDF from a MemoryStream, adding a text fragment to the first page, and
// saving the modified document.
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
        const string inputPath  = "Sample51.pdf";
        const string outputPath = "StreamTextInserted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF into a MemoryStream
        byte[] pdfBytes = File.ReadAllBytes(inputPath);
        using (MemoryStream ms = new MemoryStream(pdfBytes))
        {
            // Open the document from the stream
            using (Document doc = new Document(ms))
            {
                // Aspose.Pdf uses 1‑based page indexing
                Page firstPage = doc.Pages[1];

                // Create a text fragment and add it to the page
                TextFragment tf = new TextFragment("Stream Text");
                firstPage.Paragraphs.Add(tf);

                // Save the modified document to a file
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"Text inserted and saved to '{outputPath}'.");
    }
}