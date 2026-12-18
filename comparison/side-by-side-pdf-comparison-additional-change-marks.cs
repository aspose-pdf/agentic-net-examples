// Side‑by‑Side PDF Comparison with Change Marks
//
// Loads two PDF files, configures side‑by‑side comparison options to include additional change
// marks, and generates a visual comparison PDF using Aspose.Pdf's SideBySidePdfComparer.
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
        const string outputPdf = "comparison.pdf";

        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        try
        {
            using (Document doc1 = new Document(firstPdf))
            using (Document doc2 = new Document(secondPdf))
            {
                // Configure side‑by‑side comparison options
                var options = new SideBySideComparisonOptions
                {
                    AdditionalChangeMarks = true
                };

                // Perform the visual side‑by‑side comparison (static class)
                SideBySidePdfComparer.Compare(doc1, doc2, outputPdf, options);
            }

            Console.WriteLine($"Side‑by‑side comparison saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
