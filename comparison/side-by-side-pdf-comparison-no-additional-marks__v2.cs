// Compare Two PDFs Side‑by‑Side without Additional Change Marks
//
// Loads two PDF files, disables additional change marks, compares them using Aspose.Pdf's
// side‑by‑side comparer, and saves the resulting comparison PDF.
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
        const string outputPath = "comparison.pdf";

        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        try
        {
            // Load both PDFs with deterministic disposal
            using (Document doc1 = new Document(pdfPath1))
            using (Document doc2 = new Document(pdfPath2))
            {
                // Configure comparison options – disable additional change marks
                var options = new SideBySideComparisonOptions
                {
                    AdditionalChangeMarks = false
                };

                // SideBySidePdfComparer is a static class; use its static Compare method.
                // The overload requires the two source documents, the target file path, and the options.
                SideBySidePdfComparer.Compare(doc1, doc2, outputPath, options);
            }

            Console.WriteLine($"Comparison PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
