// Side-by-Side PDF Comparison with Change Marks
//
// Loads two PDF files, enables AdditionalChangeMarks, performs a side‑by‑side comparison, and saves
// the resulting PDF.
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
        const string leftPath   = "left.pdf";
        const string rightPath  = "right.pdf";
        const string resultPath = "comparison.pdf";

        if (!File.Exists(leftPath) || !File.Exists(rightPath))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load the two PDFs to be compared
        using (Document leftDoc  = new Document(leftPath))
        using (Document rightDoc = new Document(rightPath))
        {
            // Set up side‑by‑side comparison options
            var options = new SideBySideComparisonOptions
            {
                // Enable visual markers for insertions, deletions, etc.
                AdditionalChangeMarks = true
            };

            // Perform the comparison; SideBySidePdfComparer is a static class.
            // Its Compare method is static and requires the output path (or stream) as the third argument.
            SideBySidePdfComparer.Compare(leftDoc, rightDoc, resultPath, options);

            Console.WriteLine($"Side‑by‑side comparison saved to '{resultPath}'.");
        }
    }
}
