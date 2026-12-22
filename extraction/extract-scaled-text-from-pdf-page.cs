// Load PDF, configure TextAbsorber.ExtractionOptions.ScaleFactor to 2.0 for page 13, extract
// widened column text, and save to output.txt.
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
            // Configure extraction options – use constructor to set the formatting mode
            var extractionOpts = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                // Increase the scale factor to 2.0 for better column detection on the target page
                ScaleFactor = 2.0f
                // Uncomment the following line if column layout handling is required
                // ColumnLayout = true
            };

            // Create a TextAbsorber and assign the configured options
            TextAbsorber absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOpts
            };

            // Apply the absorber to page 13 (Aspose.Pdf uses 1‑based indexing)
            pdfDoc.Pages[13].Accept(absorber);

            // Retrieve the extracted text
            string extractedText = absorber.Text ?? string.Empty;

            // Save the extracted text to a plain‑text file
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Extracted text from page 13 saved to '{outputPath}'.");
    }
}
