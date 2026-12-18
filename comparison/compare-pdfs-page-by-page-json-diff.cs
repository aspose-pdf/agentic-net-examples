// Compare Two PDFs Page‑by‑Page and Export Diff as JSON
//
// The example loads two PDF files, performs a textual page‑by‑page comparison using
// Aspose.Pdf.Comparison, and writes the resulting diff operations to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string diffJsonPath = "diff.json";

        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both PDF files not found.");
            return;
        }

        try
        {
            using (Document doc1 = new Document(pdfPath1))
            using (Document doc2 = new Document(pdfPath2))
            {
                // Textual comparison page‑by‑page. The method returns a list per page.
                List<List<DiffOperation>> pageDiffs = TextPdfComparer.CompareDocumentsPageByPage(
                    doc1,
                    doc2,
                    new ComparisonOptions());

                // Flatten the per‑page diff collections into a single list for JSON output.
                List<DiffOperation> flatDiffs = pageDiffs.SelectMany(p => p).ToList();

                // Generate JSON diff report.
                var jsonGenerator = new JsonDiffOutputGenerator();
                jsonGenerator.GenerateOutput(flatDiffs, diffJsonPath);

                Console.WriteLine($"Diff JSON saved to '{diffJsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
