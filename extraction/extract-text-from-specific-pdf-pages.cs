// Extract Text from Specific PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting text from pages 2 to 4 using TextAbsorber,
// and saving the result to a text file.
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

        // Load the PDF document with deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Create a TextAbsorber for extracting text
            TextAbsorber absorber = new TextAbsorber
            {
                ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            };

            // Extract text from pages 2 through 4 (1‑based indexing)
            for (int i = 2; i <= 4 && i <= pdfDoc.Pages.Count; i++)
            {
                pdfDoc.Pages[i].Accept(absorber);
            }

            // Save the extracted text to a plain text file
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}