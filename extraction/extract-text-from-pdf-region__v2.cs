// Extract Text from a Specific PDF Page Region
//
// Shows how to load a PDF, define a rectangle covering the middle of a page, limit text extraction
// to that region using TextAbsorber with TextSearchOptions, and save the extracted text to a file.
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

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Use 1‑based indexing to get the first page
            Page page = doc.Pages[1];

            // Determine page dimensions
            double pageWidth = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;

            // Define a rectangle covering the middle half of the page
            double llx = pageWidth * 0.25; // lower‑left X
            double lly = pageHeight * 0.25; // lower‑left Y
            double urx = pageWidth * 0.75; // upper‑right X
            double ury = pageHeight * 0.75; // upper‑right Y
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);

            // Configure TextAbsorber to extract text only from the defined region
            // 1. Set extraction options with a formatting mode (Pure = plain text)
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            // 2. Limit the search to the rectangle via TextSearchOptions
            var absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOptions,
                TextSearchOptions = new TextSearchOptions(rect)
            };

            // Apply absorber to the page
            page.Accept(absorber);
            string extractedText = absorber.Text;

            // Write the extracted text to a plain‑text file
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}
