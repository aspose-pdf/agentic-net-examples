// Extract Pure-Formatted Text from a Specific PDF Page
//
// Demonstrates loading a PDF, extracting pure‑formatted text from page 21 using TextAbsorber with
// Pure mode, and saving the result to a UTF‑8 text file.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 21 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 21)
            {
                Console.Error.WriteLine("The document does not contain page 21.");
                return;
            }

            // Create a TextAbsorber with Pure formatting mode
            var absorber = new TextAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Process only page 21
            doc.Pages[21].Accept(absorber);

            // Write the extracted text to the output file using UTF‑8 encoding
            File.WriteAllText(outputPath, absorber.Text, Encoding.UTF8);
        }

        Console.WriteLine($"Formatted text from page 21 saved to '{outputPath}'.");
    }
}
