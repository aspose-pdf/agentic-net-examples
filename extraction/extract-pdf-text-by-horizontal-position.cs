// Load the PDF, extract text, sort fragments by X coordinate, and save ordered text to per-page txt
// files.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "ExtractedPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate using 1‑based page indexing (Aspose.Pdf uses 1‑based indexes)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                // Create a TextFragmentAbsorber to extract text fragments from the current page
                TextFragmentAbsorber absorber = new TextFragmentAbsorber
                {
                    ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
                };

                // Apply the absorber to the specific page
                pdfDoc.Pages[pageNum].Accept(absorber);

                // Retrieve the collection of TextFragment objects, sort by X coordinate, and trim each fragment
                var fragments = absorber.TextFragments
                                        .Cast<TextFragment>()
                                        .OrderBy(f => f.Position.XIndent)
                                        .Select(f => f.Text.Trim());

                // Combine the sorted fragments into a single string (space‑separated)
                string pageText = string.Join(" ", fragments);

                // Write the ordered text to a per‑page .txt file
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNum}.txt");
                File.WriteAllText(outputPath, pageText);
            }
        }

        Console.WriteLine("Text extraction and ordering completed.");
    }
}
