// Compare PDFs Page‑by‑Page and Generate HTML Diff
//
// Loads two PDF files, compares their text content page by page within a defined rectangle, and
// saves the differences as an HTML report.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;

class Program
{
    static void Main()
    {
        const string firstPdfPath = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string diffHtmlPath = "diff.html";

        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"File not found: {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"File not found: {secondPdfPath}");
            return;
        }

        // Load the two source PDFs inside using blocks for deterministic disposal.
        using (Document doc1 = new Document(firstPdfPath))
        using (Document doc2 = new Document(secondPdfPath))
        {
            // Define the area of the pages to be compared via ComparisonOptions.
            // The ExtractionArea property of ComparisonOptions expects a Rectangle that
            // represents the region to compare.
            ComparisonOptions options = new ComparisonOptions
            {
                ExtractionArea = new Aspose.Pdf.Rectangle(0, 0, 500, 800)
            };

            // Perform a page‑by‑page text comparison. The method returns a list where
            // each inner list contains the DiffOperation objects for a single page.
            List<List<DiffOperation>> diffPages =
                TextPdfComparer.CompareDocumentsPageByPage(doc1, doc2, options);

            // Render the textual diff as a single HTML file.
            var htmlGenerator = new HtmlDiffOutputGenerator();
            htmlGenerator.GenerateOutput(diffPages, diffHtmlPath);

            Console.WriteLine($"Diff HTML saved to '{diffHtmlPath}'.");
        }
    }
}
