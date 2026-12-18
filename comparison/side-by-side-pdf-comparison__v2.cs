// Create Side‑by‑Side PDF Comparison
//
// Loads two PDF files, compares them page by page using Aspose.Pdf's side‑by‑side comparer, and
// saves the combined comparison PDF.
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
        const string pdf1Path = "first.pdf";
        const string pdf2Path = "second.pdf";
        const string outputPath = "side_by_side.pdf";

        // Verify that both input files exist
        if (!File.Exists(pdf1Path) || !File.Exists(pdf2Path))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        try
        {
            // Load the PDFs into Document objects
            using (var doc1 = new Document(pdf1Path))
            using (var doc2 = new Document(pdf2Path))
            {
                // Configure comparison options (default settings are sufficient for a basic side‑by‑side view)
                var options = new SideBySideComparisonOptions();

                // Perform the side‑by‑side comparison and save the resulting PDF
                SideBySidePdfComparer.Compare(doc1, doc2, outputPath, options);
            }

            Console.WriteLine($"Side‑by‑side comparison PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during comparison: {ex.Message}");
        }
    }
}
