// Load PDF, configure TextAbsorber.ExtractionOptions.ScaleFactor to 0.1 for page 28, extract fine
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
        const int targetPageNumber = 28; // 1‑based index

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the requested page exists
            if (targetPageNumber < 1 || targetPageNumber > pdfDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} is out of range. Document has {pdfDoc.Pages.Count} pages.");
                return;
            }

            // Configure TextAbsorber with a low ScaleFactor (0.1) for fine column extraction
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.1f // reduces the resolution used for text extraction
            };

            TextAbsorber absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOptions
            };

            // Extract text from the specific page
            Page page = pdfDoc.Pages[targetPageNumber];
            page.Accept(absorber);

            // Write the extracted text to a UTF‑8 text file
            File.WriteAllText(outputTxtPath, absorber.Text ?? string.Empty);
            Console.WriteLine($"Extracted text from page {targetPageNumber} saved to '{outputTxtPath}'.");
        }
    }
}
