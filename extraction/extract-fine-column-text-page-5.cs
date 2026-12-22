// Load PDF, configure TextAbsorber.ExtractionOptions.ScaleFactor to 0.1 for page 5, extract fine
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
            // Ensure the document has at least 5 pages.
            if (pdfDoc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The PDF does not contain page 5.");
                return;
            }

            // Create a TextAbsorber to extract text.
            TextAbsorber absorber = new TextAbsorber();

            // Configure extraction options. The constructor now requires a TextFormattingMode.
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.1,
                // Uncomment the line below if you need explicit column layout handling.
                // ColumnLayout = true
            };

            absorber.ExtractionOptions = extractionOptions;

            // Extract text only from page 5 (1‑based indexing).
            pdfDoc.Pages[5].Accept(absorber);

            // Write the extracted text to the output file.
            File.WriteAllText(outputTxtPath, absorber.Text ?? string.Empty);
        }

        Console.WriteLine($"Text from page 5 saved to '{outputTxtPath}'.");
    }
}
