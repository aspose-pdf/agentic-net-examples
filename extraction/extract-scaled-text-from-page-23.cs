// Extract Scaled Multi-Column Text from a Specific PDF Page
//
// Shows how to load a PDF, set TextAbsorber extraction options with a 0.5 scale factor for page 23,
// extract multi‑column text, and write the result to a plain‑text file.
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "output.txt";
        const int targetPageNumber = 23; // 1‑based index

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Prepare a TextAbsorber
            TextAbsorber absorber = new TextAbsorber();

            // Configure extraction options.
            // The constructor requires a TextFormattingMode enum value.
            // ScaleFactor reduces the resolution used for text detection (0.5 = 50%).
            // ColumnLayout is not available in the referenced version; multi‑column extraction
            // is performed automatically when possible.
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.5f
                // ColumnLayout property is not present in this version of Aspose.Pdf.
                // If a newer version is used, you can enable it via:
                // ColumnLayout = true,
            };

            absorber.ExtractionOptions = extractionOptions;

            // Ensure the requested page exists
            if (targetPageNumber < 1 || targetPageNumber > pdfDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} is out of range. Document has {pdfDoc.Pages.Count} pages.");
                return;
            }

            // Extract text from the specific page
            pdfDoc.Pages[targetPageNumber].Accept(absorber);
            string extractedText = absorber.Text ?? string.Empty;

            // Write the extracted text to a plain‑text file
            File.WriteAllText(outputTxtPath, extractedText);
            Console.WriteLine($"Extracted text from page {targetPageNumber} saved to '{outputTxtPath}'.");
        }
    }
}
