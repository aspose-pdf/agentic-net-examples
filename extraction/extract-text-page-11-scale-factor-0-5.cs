// Load PDF, configure TextAbsorber.ExtractionOptions.ScaleFactor to 0.5 for page 11, extract multi-
// column text, and write to output.txt.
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

        // Load the PDF inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 11 pages.
            if (pdfDoc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document does not contain page 11.");
                return;
            }

            // Create a TextAbsorber and configure extraction options.
            TextAbsorber absorber = new TextAbsorber();

            // Set up extraction options:
            // - ScaleFactor = 0.5 (process at half the original size)
            // - TextFormattingMode = Pure (raw text without formatting)
            // Note: Multi‑column layout handling is performed automatically by the absorber;
            // the ColumnLayout property is not available in the current Aspose.Pdf version.
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.5f
            };

            // Apply the absorber only to page 11 (1‑based indexing).
            Page page11 = pdfDoc.Pages[11];
            page11.Accept(absorber);

            // Write the extracted text to the output file.
            File.WriteAllText(outputTxtPath, absorber.Text ?? string.Empty);
        }

        Console.WriteLine($"Text extracted from page 11 and saved to '{outputTxtPath}'.");
    }
}
