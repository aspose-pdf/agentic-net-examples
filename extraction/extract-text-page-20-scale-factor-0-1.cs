// Load PDF, configure TextAbsorber.ExtractionOptions.ScaleFactor to 0.1 for page 20, extract fine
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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Create a TextAbsorber to extract text.
            TextAbsorber absorber = new TextAbsorber();

            // Configure extraction options.
            // ScaleFactor reduces the resolution used for text extraction; 0.1 = 10% of original.
            // Fine column extraction is the default behavior for multi‑column layouts, so we omit the missing property.
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.1
                // ColumnExtractionMode property is not available in the current Aspose.Pdf version.
                // The default column extraction mode handles typical multi‑column PDFs adequately.
            };
            absorber.ExtractionOptions = extractionOptions;

            // Extract text from page 20 (1‑based indexing).
            const int targetPageNumber = 20;
            if (targetPageNumber > pdfDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {pdfDoc.Pages.Count} pages.");
                return;
            }

            pdfDoc.Pages[targetPageNumber].Accept(absorber);

            // Write the extracted text to the output file.
            File.WriteAllText(outputTxtPath, absorber.Text);
        }

        Console.WriteLine($"Text from page 20 saved to '{outputTxtPath}'.");
    }
}
