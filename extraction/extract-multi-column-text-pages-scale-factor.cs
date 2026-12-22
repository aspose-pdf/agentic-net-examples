// Extract Text from Pages 3‑4 with ScaleFactor 0.5
//
// Demonstrates loading a PDF, configuring TextExtractionOptions with a 0.5 ScaleFactor, and
// extracting multi‑column text from pages 3 and 4 using TextAbsorber, then saving it to a text
// file.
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
        const string inputPdfPath  = "input.pdf";
        const string outputTxtPath = "output.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing).
            if (pdfDoc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The PDF does not contain pages 3 and 4.");
                return;
            }

            // Configure text extraction options:
            // - TextFormattingMode must be supplied (Pure extracts plain text).
            // - ScaleFactor 0.5 reduces the resolution used for layout analysis.
            //   Multi‑column detection is performed automatically when possible; the
            //   ColumnLayout property is not present in the current API version.
            var extractionOpts = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.5
            };

            // Create a TextAbsorber and assign the extraction options.
            var absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOpts
            };

            // Apply the absorber to pages 3 and 4.
            pdfDoc.Pages[3].Accept(absorber);
            pdfDoc.Pages[4].Accept(absorber);

            // Write the extracted text to the output file.
            File.WriteAllText(outputTxtPath, absorber.Text);
        }

        Console.WriteLine($"Text extracted from pages 3 and 4 and saved to '{outputTxtPath}'.");
    }
}
