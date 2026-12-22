// Extract Pure Text from Specific PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting clean formatted text from a specific page
// using TextAbsorber in Pure mode, and saving the result to a text file.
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
        const int targetPageNumber = 18; // 1‑based index

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPdfPath))
        {
            // Verify that the requested page exists
            if (targetPageNumber < 1 || targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} is out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            // Set up a TextAbsorber with Pure formatting mode to get clean formatted text
            Aspose.Pdf.Text.TextAbsorber absorber = new Aspose.Pdf.Text.TextAbsorber();
            absorber.ExtractionOptions = new Aspose.Pdf.Text.TextExtractionOptions(
                Aspose.Pdf.Text.TextExtractionOptions.TextFormattingMode.Pure);

            // Extract text from the specific page
            doc.Pages[targetPageNumber].Accept(absorber);
            string extractedText = absorber.Text ?? string.Empty;

            // Write the extracted text to the output file
            File.WriteAllText(outputTxtPath, extractedText);
        }

        Console.WriteLine($"Text from page {targetPageNumber} has been written to '{outputTxtPath}'.");
    }
}