// Insert Text at Top and Bottom of PDF
//
// Shows how to open a PDF, add a text fragment to the top of the first page and the bottom of the
// last page, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample14.pdf";
        const string outputPath = "SampleTopBottom.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ---------- Insert text at the top of the first page ----------
            // Aspose.Pdf uses 1‑based page indexing
            Page firstPage = doc.Pages[1];

            // Determine a Y coordinate near the top (page height minus a margin)
            double topY = firstPage.PageInfo.Height - 20; // 20 points margin from top
            TextFragment topFragment = new TextFragment("Top Line")
            {
                // Position uses the coordinate system where (0,0) is bottom‑left
                Position = new Position(20, topY) // 20 points from left edge
            };
            firstPage.Paragraphs.Add(topFragment);

            // ---------- Insert text at the bottom of the last page ----------
            Page lastPage = doc.Pages[doc.Pages.Count];

            // Y coordinate near the bottom (margin from bottom)
            double bottomY = 20; // 20 points above the bottom edge
            TextFragment bottomFragment = new TextFragment("Bottom Line")
            {
                Position = new Position(20, bottomY)
            };
            lastPage.Paragraphs.Add(bottomFragment);

            // Save the modified document. Document.Save(string) always writes PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}