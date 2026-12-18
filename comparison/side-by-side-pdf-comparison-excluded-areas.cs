// Side-by-Side PDF Comparison with Excluded Areas
//
// Demonstrates loading two PDFs, defining exclusion rectangles for the first document, and
// performing a side‑by‑side text comparison using Aspose.Pdf, then saving the combined result.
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
        const string pdfPath1 = "document1.pdf";
        const string pdfPath2 = "document2.pdf";
        const string outputPath = "side_by_side_comparison.pdf";

        // Verify input files exist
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

        // Define exclusion rectangles for the first PDF (coordinates: llx, lly, urx, ury)
        var excludeAreas1 = new List<Aspose.Pdf.Rectangle>
        {
            new Aspose.Pdf.Rectangle(100, 500, 300, 550) // example area to ignore
        };

        // Configure comparison options – use default comparison mode (text is compared by default)
        var compareOptions = new SideBySideComparisonOptions
        {
            ExcludeAreas1 = excludeAreas1.ToArray()
            // ExcludeAreas2 can be set similarly for the second document if required
        };

        try
        {
            // Load the source PDFs
            using (var doc1 = new Document(pdfPath1))
            using (var doc2 = new Document(pdfPath2))
            {
                // Perform side‑by‑side comparison and save the result
                SideBySidePdfComparer.Compare(doc1, doc2, outputPath, compareOptions);
            }

            Console.WriteLine($"Comparison completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during comparison: {ex.Message}");
        }
    }
}
