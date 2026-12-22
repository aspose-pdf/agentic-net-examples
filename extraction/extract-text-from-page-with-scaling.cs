// Extract Text from Specific PDF Page with ScaleFactor
//
// Demonstrates loading a PDF, configuring TextAbsorber extraction options with a ScaleFactor of 2.0
// for page 25, extracting the widened column text, and saving it to a text file.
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
        const int targetPageNumber = 25;
        const double scaleFactor = 2.0;

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the requested page exists
            if (targetPageNumber < 1 || targetPageNumber > pdfDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} is out of range. Document has {pdfDoc.Pages.Count} pages.");
                return;
            }

            // Configure text extraction options – a formatting mode is required by the constructor.
            TextExtractionOptions extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = scaleFactor // enlarges the area considered for column detection.
            };

            // Create a TextAbsorber with the configured options
            TextAbsorber absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOptions
            };

            // Extract text from the specific page (page numbers are 1‑based)
            pdfDoc.Pages[targetPageNumber].Accept(absorber);

            // Write the extracted text to the output file
            File.WriteAllText(outputTxtPath, absorber.Text ?? string.Empty);
        }

        Console.WriteLine($"Text from page {targetPageNumber} saved to '{outputTxtPath}'.");
    }
}
