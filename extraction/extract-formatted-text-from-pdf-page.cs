// Extract Formatted Text from a Specific PDF Page (Pure Mode)
//
// The example loads a PDF, verifies that page 14 exists, extracts the page's text using
// Aspose.Pdf's TextDevice in Pure formatting mode, and saves the result to a UTF-8 text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 14 exists (pages are 1‑based)
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("Document has fewer than 14 pages.");
                return;
            }

            Page page = doc.Pages[14];

            // Set extraction options to Pure formatting mode
            TextExtractionOptions options = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Create a TextDevice that writes UTF‑8 encoded text
            TextDevice textDevice = new TextDevice(options, Encoding.UTF8);

            // Process the page and write the result to the output file
            using (FileStream fs = File.Create(outputPath))
            {
                textDevice.Process(page, fs);
            }
        }

        Console.WriteLine($"Formatted text from page 14 saved to '{outputPath}'.");
    }
}
