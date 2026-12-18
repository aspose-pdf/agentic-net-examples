// Side‑by‑Side PDF Comparison Ignoring Spaces
//
// Loads two PDF files, sets comparison options to show additional change marks and ignore
// whitespace differences, performs a side‑by‑side visual comparison with Aspose.Pdf, and saves the
// resulting PDF.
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
        const string resultPdf = "comparison_result.pdf";

        // Verify that both input files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load the PDFs into Document objects
        using (Document doc1 = new Document(firstPdf))
        using (Document doc2 = new Document(secondPdf))
        {
            // Set up comparison options: show change marks and ignore whitespace differences
            var compareOptions = new SideBySideComparisonOptions
            {
                AdditionalChangeMarks = true,
                ComparisonMode = ComparisonMode.IgnoreSpaces
            };

            // Perform side‑by‑side visual comparison and save the output PDF
            SideBySidePdfComparer.Compare(doc1, doc2, resultPdf, compareOptions);
        }

        Console.WriteLine($"Comparison PDF saved to '{resultPdf}'.");
    }
}
