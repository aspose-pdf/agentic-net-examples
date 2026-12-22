// Load PDF, process page 32 with TextDevice in Pure mode, extract clean formatted text, and save to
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 32 pages (Aspose.Pdf uses 1‑based indexing).
                if (doc.Pages.Count < 32)
                {
                    Console.Error.WriteLine("The document does not contain page 32.");
                    return;
                }

                // Get page 32.
                Page page = doc.Pages[32];

                // Configure text extraction to use Pure formatting mode.
                var absorber = new TextAbsorber();
                absorber.ExtractionOptions = new TextExtractionOptions(
                    TextExtractionOptions.TextFormattingMode.Pure);

                // Process only the selected page.
                page.Accept(absorber);

                // Retrieve the extracted clean formatted text.
                string extractedText = absorber.Text;

                // Save the extracted text to a plain .txt file using UTF‑8 encoding.
                File.WriteAllText(outputPath, extractedText, Encoding.UTF8);
            }

            Console.WriteLine($"Text from page 32 saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
