// Side-by-Side PDF Comparison with Excluded Areas
//
// Shows how to load two PDFs, define exclusion rectangles for the second document, perform a
// side‑by‑side comparison, and save the combined result as a PDF.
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
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string outputPath = "comparison_side_by_side.pdf";

        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load the two source PDFs inside using blocks for deterministic disposal.
        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Define rectangles to exclude from comparison (coordinates are in points).
            // Use fully qualified Aspose.Pdf.Rectangle to avoid ambiguity.
            Aspose.Pdf.Rectangle excludeRect1 = new Aspose.Pdf.Rectangle(50, 750, 200, 800); // example area on page 1
            Aspose.Pdf.Rectangle excludeRect2 = new Aspose.Pdf.Rectangle(300, 100, 500, 150); // another example area

            // Configure side‑by‑side comparison options.
            SideBySideComparisonOptions compareOptions = new SideBySideComparisonOptions
            {
                // ExcludeAreas2 corresponds to the second document's exclusion zones.
                ExcludeAreas2 = new[] { excludeRect1, excludeRect2 }
                // No CompareText property – text comparison is the default behavior.
            };

            // Perform the side‑by‑side comparison and save the result directly.
            SideBySidePdfComparer.Compare(doc1, doc2, outputPath, compareOptions);
        }

        Console.WriteLine($"Side‑by‑side comparison saved to '{outputPath}'.");
    }
}
