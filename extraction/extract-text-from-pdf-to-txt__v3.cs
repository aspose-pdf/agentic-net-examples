// Extract Text from PDF Using Pure Formatting Mode
//
// Demonstrates loading a PDF, extracting all page text with TextAbsorber in Pure formatting mode,
// and saving the concatenated result to a UTF‑8 text file.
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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Use TextAbsorber with Pure formatting mode to extract text.
            var absorber = new TextAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Extract text from all pages.
            doc.Pages.Accept(absorber);

            // Write the concatenated text to a plain‑text file.
            File.WriteAllText(outputPath, absorber.Text, Encoding.UTF8);
        }

        Console.WriteLine($"Text extracted to '{outputPath}'.");
    }
}
