// Load PDF, process page 9 with TextDevice in Pure mode, extract clean text, and write to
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 9)
                {
                    Console.Error.WriteLine("The document does not contain page 9.");
                    return;
                }

                // Configure text extraction to use Pure formatting mode (clean text)
                var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

                // Use TextFragmentAbsorber (the correct API) and assign the extraction options
                var absorber = new TextFragmentAbsorber();
                absorber.ExtractionOptions = extractionOptions;

                // Process only page 9
                doc.Pages[9].Accept(absorber);

                // The absorber now contains the clean text of page 9
                string extractedText = absorber.Text;

                // Write the clean text to the output file (UTF‑8)
                File.WriteAllText(outputPath, extractedText);
            }

            Console.WriteLine($"Text from page 9 has been written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
