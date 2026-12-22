// Extract Wide Column Text from Page 30 with High ScaleFactor
//
// Loads a PDF, configures a TextAbsorber with a ScaleFactor of 10 to improve wide‑column detection,
// extracts text from page 30, and saves it to a text file.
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

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 30 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 30)
            {
                Console.Error.WriteLine("The document contains fewer than 30 pages.");
                return;
            }

            // Configure TextAbsorber with a high ScaleFactor for better column detection.
            // The constructor now requires a TextFormattingMode argument.
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 10
                // Wide column layout is the default behavior when ColumnLayoutMode is not set.
                // If a future version provides ColumnLayoutMode, it can be added here.
            };

            TextAbsorber absorber = new TextAbsorber { ExtractionOptions = extractionOptions };

            // Extract text from page 30 only
            doc.Pages[30].Accept(absorber);

            // Write the extracted text to a plain‑text file
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Text from page 30 saved to '{outputPath}'.");
    }
}
