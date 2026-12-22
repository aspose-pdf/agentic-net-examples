// Extract Raw Content from PDF Page 17
//
// Demonstrates loading a PDF, accessing page 17, and extracting its raw content stream using
// Aspose.Pdf's TextAbsorber in Raw formatting mode, then saving it to a text file.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 17 pages (1‑based indexing)
            if (doc.Pages.Count < 17)
            {
                Console.Error.WriteLine("Document contains fewer than 17 pages.");
                return;
            }

            // Access page 17
            Page page = doc.Pages[17];

            // Use TextAbsorber with Raw formatting mode to get the unprocessed content stream
            var absorber = new TextAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Raw);

            // Extract raw content from the specific page
            page.Accept(absorber);
            string rawContent = absorber.Text;

            // Write the extracted raw content to a text file (UTF‑8)
            File.WriteAllText(outputPath, rawContent, Encoding.UTF8);
        }

        Console.WriteLine($"Raw content from page 17 saved to '{outputPath}'.");
    }
}
