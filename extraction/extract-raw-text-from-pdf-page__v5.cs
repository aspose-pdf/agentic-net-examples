// Load PDF, process page 23 with TextDevice in Raw mode, extract raw page data, and save to
// output.txt.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document contains at least 23 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 23)
            {
                Console.Error.WriteLine("The document has fewer than 23 pages.");
                return;
            }

            // Retrieve page 23
            Page page = doc.Pages[23];

            // Extract raw page data using TextAbsorber with Raw formatting mode
            var absorber = new TextAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Raw);
            page.Accept(absorber);

            // Convert the extracted text to UTF‑8 and write to file
            File.WriteAllText(outputPath, absorber.Text, Encoding.UTF8);
        }

        Console.WriteLine($"Raw page data from page 23 saved to '{outputPath}'.");
    }
}
