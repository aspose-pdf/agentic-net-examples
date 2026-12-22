// Extract Text from Page 22 with High Scale Factor
//
// Loads a PDF, sets TextAbsorber's ScaleFactor to 10 for higher extraction accuracy, extracts text
// from page 22, and writes the result to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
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

        // Load the PDF document with deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Verify the document has at least 22 pages (1‑based indexing)
            if (pdfDoc.Pages.Count < 22)
            {
                Console.Error.WriteLine("Document contains fewer than 22 pages.");
                return;
            }

            // Create TextExtractionOptions – the constructor now requires a formatting mode
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                // Increase scale factor for higher accuracy (10x)
                ScaleFactor = 10
                // Note: Column layout handling (e.g., Wide) is not available in this API version.
            };

            // Create a TextAbsorber and assign the configured extraction options
            TextAbsorber absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOptions
            };

            // Extract text from page 22 only
            pdfDoc.Pages[22].Accept(absorber);

            // Save the extracted text to a plain‑text file
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Extracted text from page 22 saved to '{outputPath}'.");
    }
}
