// Extract Text from PDF Preserving Layout
//
// Shows how to load a PDF, extract text from all pages using TextAbsorber in Pure formatting mode
// to keep original spacing, and write the result to a UTF‑8 text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Use TextAbsorber to extract text while preserving original layout
            var absorber = new TextAbsorber();

            // Preserve spacing between characters and words by using Pure formatting mode
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Extract text from all pages
            doc.Pages.Accept(absorber);

            // Write the extracted text to the output file (UTF‑8)
            File.WriteAllText(outputPath, absorber.Text, Encoding.UTF8);
        }

        Console.WriteLine($"Text extraction completed. Output saved to '{outputPath}'.");
    }
}
