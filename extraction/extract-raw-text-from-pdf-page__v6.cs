// Extract Raw Text from a Specific PDF Page
//
// Shows how to load a PDF, extract the raw text of page 34 using TextAbsorber in Raw formatting
// mode, and write the result to a text file.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 34 exists (pages are 1‑based)
            if (doc.Pages.Count < 34)
            {
                Console.Error.WriteLine("The document contains fewer than 34 pages.");
                return;
            }

            // Configure extraction options for raw text mode
            TextExtractionOptions extractionOptions = new TextExtractionOptions(
                TextExtractionOptions.TextFormattingMode.Raw);

            // Use TextAbsorber (core API) instead of the non‑existent TextDevice
            TextAbsorber absorber = new TextAbsorber(extractionOptions);

            // Process page 34
            Page page = doc.Pages[34];
            absorber.Visit(page);

            // Retrieve the raw page content
            string rawContent = absorber.Text;

            // Write the extracted content to a text file
            File.WriteAllText(outputPath, rawContent);
        }

        Console.WriteLine($"Raw content of page 34 saved to '{outputPath}'.");
    }
}
