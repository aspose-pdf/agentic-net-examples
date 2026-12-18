// Flat Text PDF Comparison with Delete-First Priority and Markdown Output
//
// The example loads two PDF documents, configures the comparison to prioritize delete operations,
// performs a flat‑text comparison, and saves the differences as a Markdown file.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;

class Program
{
    static void Main()
    {
        const string firstPdfPath = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string markdownPath = "comparison.md";

        // Verify input files exist
        if (!File.Exists(firstPdfPath) || !File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load the two PDFs inside using blocks for deterministic disposal
        using (Document doc1 = new Document(firstPdfPath))
        using (Document doc2 = new Document(secondPdfPath))
        {
            // Configure comparison to prioritize delete operations
            ComparisonOptions compOptions = new ComparisonOptions
            {
                EditOperationsOrder = EditOperationsOrder.DeleteFirst
            };

            // Perform flat‑text comparison (entire document as a single text stream)
            // TextPdfComparer.CompareFlatDocuments returns List<DiffOperation>, not IList.
            List<DiffOperation> diffs = TextPdfComparer.CompareFlatDocuments(doc1, doc2, compOptions);

            // Save the comparison result as Markdown
            new MarkdownDiffOutputGenerator().GenerateOutput(diffs, markdownPath);
        }

        Console.WriteLine($"Flat‑text comparison saved to '{markdownPath}'.");
    }
}
