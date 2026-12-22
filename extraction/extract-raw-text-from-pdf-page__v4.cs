// Load PDF, process page 20 with TextDevice in Raw mode, extract raw page content, and save to
// output.txt.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
        {
            // Ensure the document has at least 20 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 20)
            {
                Console.Error.WriteLine("The document does not contain page 20.");
                return;
            }

            // Configure TextAbsorber to extract raw page content
            Aspose.Pdf.Text.TextAbsorber absorber = new Aspose.Pdf.Text.TextAbsorber();
            absorber.ExtractionOptions = new Aspose.Pdf.Text.TextExtractionOptions(
                Aspose.Pdf.Text.TextExtractionOptions.TextFormattingMode.Raw);

            // Apply the absorber to page 20 only
            doc.Pages[20].Accept(absorber);

            // Write the extracted raw content to a text file
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Raw content of page 20 saved to '{outputPath}'.");
    }
}