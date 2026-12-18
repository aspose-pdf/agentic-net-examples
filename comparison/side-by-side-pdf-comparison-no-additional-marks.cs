// Side‑by‑Side PDF Comparison without Change Marks
//
// Loads two PDF files, disables additional change‑mark annotations, compares them side‑by‑side, and
// saves the resulting comparison PDF.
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
        const string firstPdfPath = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string outputPath = "comparison.pdf";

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
            // Configure side‑by‑side comparison options
            var options = new SideBySideComparisonOptions
            {
                // Disable the extra change‑mark annotations that can be added during comparison
                AdditionalChangeMarks = false
            };

            // Perform the side‑by‑side comparison (static class, static method)
            SideBySidePdfComparer.Compare(doc1, doc2, outputPath, options);
        }

        Console.WriteLine($"Side‑by‑side comparison saved to '{outputPath}'.");
    }
}
