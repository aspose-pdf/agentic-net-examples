// Extract Ordered Text from PDF Pages
//
// Loads a PDF, extracts individual text fragments per page, sorts them top‑to‑bottom and
// left‑to‑right based on Y/X coordinates, and saves each page's ordered text to a separate .txt
// file.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                // Use TextFragmentAbsorber to get access to individual fragments
                var absorber = new TextFragmentAbsorber();
                absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

                // Extract text from the current page only
                pdfDoc.Pages[pageNum].Accept(absorber);

                // Sort fragments top‑to‑bottom (higher Y first), then left‑to‑right (lower X first)
                var sortedFragments = absorber.TextFragments
                    .Cast<TextFragment>()
                    .OrderByDescending(f => f.Rectangle.LLY)   // higher Y = top of page
                    .ThenBy(f => f.Rectangle.LLX)               // left‑to‑right
                    .Select(f => f.Text);

                // Combine fragments into a single string, preserving line breaks
                string pageText = string.Join(Environment.NewLine, sortedFragments);

                // Write the ordered text to a per‑page .txt file
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNum}.txt");
                File.WriteAllText(outputPath, pageText);
                Console.WriteLine($"Page {pageNum} extracted to {outputPath}");
            }
        }
    }
}
