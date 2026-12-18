// Compare PDFs with Insert-First Priority and Generate HTML Report
//
// Demonstrates loading two PDF files, configuring comparison to prioritize insert operations,
// performing a text‑only comparison, and saving the differences as an HTML report.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;

class Program
{
    static void Main()
    {
        const string firstPdf = "first.pdf";
        const string secondPdf = "second.pdf";
        const string reportHtml = "comparison_report.html";

        // Verify input files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load the two PDFs inside using blocks for deterministic disposal
        using (Document doc1 = new Document(firstPdf))
        using (Document doc2 = new Document(secondPdf))
        {
            // Set up comparison options: prioritize insert operations for text diff
            ComparisonOptions options = new ComparisonOptions
            {
                EditOperationsOrder = EditOperationsOrder.InsertFirst
            };

            // Perform a text‑only comparison (TextPdfComparer) – returns a list per page
            var pageDiffs = TextPdfComparer.CompareDocumentsPageByPage(doc1, doc2, options);

            // Generate an HTML diff report
            var htmlGenerator = new HtmlDiffOutputGenerator();
            htmlGenerator.GenerateOutput(pageDiffs, reportHtml);
        }

        Console.WriteLine($"HTML comparison report saved to '{reportHtml}'.");
    }
}
