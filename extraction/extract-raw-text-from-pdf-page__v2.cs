// Extract Raw Text from a Specific PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, extract the raw text of page 12 using TextAbsorber in
// Raw formatting mode, and write the result to a text file.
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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 12 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document contains fewer than 12 pages.");
                return;
            }

            // Retrieve page 12
            Page page = doc.Pages[12];

            // Use TextAbsorber with Raw formatting to extract the raw page content
            var absorber = new TextAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Raw);

            // Process only the selected page
            page.Accept(absorber);
            string rawContent = absorber.Text;

            // Write the raw data to a text file using UTF‑8 encoding
            File.WriteAllText(outputPath, rawContent, Encoding.UTF8);
        }

        Console.WriteLine($"Raw page data saved to '{outputPath}'.");
    }
}
