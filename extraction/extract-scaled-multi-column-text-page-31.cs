// Extract Scaled Multi‑Column Text from a Specific PDF Page
//
// Demonstrates loading a PDF, configuring TextAbsorber with a 0.5 ScaleFactor for layout analysis,
// extracting multi‑column text from page 31, and saving the result to a UTF‑8 text file.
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

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the requested page exists (pages are 1‑based)
            if (pdfDoc.Pages.Count < 31)
            {
                Console.Error.WriteLine("The document has fewer than 31 pages.");
                return;
            }

            // Configure the TextAbsorber with extraction options
            TextAbsorber absorber = new TextAbsorber();

            // TextExtractionOptions requires a formatting mode in the constructor.
            // We use Pure to get plain text without layout information.
            // ScaleFactor reduces the resolution used for layout analysis (0.5 = 50%).
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.5
                // Multi‑column detection is the default behaviour for the Pure mode.
                // If a newer version exposes a ColumnLayout property, it can be set here.
            };

            absorber.ExtractionOptions = extractionOptions;

            // Extract text from page 31 only
            pdfDoc.Pages[31].Accept(absorber);

            // Write the extracted text to a UTF‑8 text file
            File.WriteAllText(outputTxtPath, absorber.Text ?? string.Empty);
        }

        Console.WriteLine($"Text from page 31 saved to '{outputTxtPath}'.");
    }
}
