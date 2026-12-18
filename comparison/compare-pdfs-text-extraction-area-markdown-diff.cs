// Compare PDF Text Within a Specified Area and Generate Markdown Diff
//
// The example loads two PDF documents, defines a rectangular extraction area, compares their text
// page‑by‑page using Aspose.Pdf.Comparison, and writes the differences to a Markdown file.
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
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string markdownDiffPath = "diff.md";

        if (!File.Exists(pdfPath1))
        {
            Console.Error.WriteLine($"File not found: {pdfPath1}");
            return;
        }
        if (!File.Exists(pdfPath2))
        {
            Console.Error.WriteLine($"File not found: {pdfPath2}");
            return;
        }

        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Define the extraction area rectangle (coordinates in points)
            var extractionArea = new Rectangle(0, 0, 500, 800);

            var compareOptions = new ComparisonOptions
            {
                ExtractionArea = extractionArea
            };

            // Perform text comparison – returns a list of DiffOperation lists, one per page
            List<List<DiffOperation>> pageDiffs = TextPdfComparer.CompareDocumentsPageByPage(doc1, doc2, compareOptions);

            // Generate Markdown diff
            var mdGenerator = new MarkdownDiffOutputGenerator();
            mdGenerator.GenerateOutput(pageDiffs, markdownDiffPath);
        }

        Console.WriteLine($"Markdown diff saved to '{markdownDiffPath}'.");
    }
}
