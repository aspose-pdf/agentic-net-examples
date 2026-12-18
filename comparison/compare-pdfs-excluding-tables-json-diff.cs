// Compare PDFs Excluding Tables and Export Diff as JSON
//
// Demonstrates loading two PDF files, configuring ComparisonOptions to exclude tables, performing a
// page‑by‑page text comparison, and saving the differences to a JSON report.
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
        const string diffJsonPath = "diff.json";

        // Verify input files exist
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

        try
        {
            // Load the PDFs
            using (Document doc1 = new Document(firstPdfPath))
            using (Document doc2 = new Document(secondPdfPath))
            {
                // Configure comparison options – exclude tables from the text diff
                ComparisonOptions options = new ComparisonOptions
                {
                    ExcludeTables = true
                };

                // Perform a page‑by‑page text comparison
                // Returns a list where each inner list contains DiffOperation objects for a page
                List<List<DiffOperation>> pageDiffs = TextPdfComparer.CompareDocumentsPageByPage(
                    doc1, doc2, options);

                // Generate JSON diff report
                new JsonDiffOutputGenerator().GenerateOutput(pageDiffs, diffJsonPath);
            }

            Console.WriteLine($"Comparison completed. Diff saved to '{diffJsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during comparison: {ex.Message}");
        }
    }
}
