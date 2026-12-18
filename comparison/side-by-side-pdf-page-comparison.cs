// Compare First Pages of Two PDFs Side by Side
//
// Demonstrates loading two PDF documents, comparing their first pages side‑by‑side using
// Aspose.Pdf.Comparison, and saving the result as a new PDF file.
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

        // Verify input files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        try
        {
            // Load both PDFs inside using blocks for deterministic disposal
            using (Document doc1 = new Document(pdfPath1))
            using (Document doc2 = new Document(pdfPath2))
            {
                // Ensure both documents contain at least one page
                if (doc1.Pages.Count == 0 || doc2.Pages.Count == 0)
                {
                    Console.Error.WriteLine("One of the PDFs does not contain any pages.");
                    return;
                }

                // Prepare side‑by‑side comparison options (default options are fine)
                var options = new SideBySideComparisonOptions
                {
                    // Example of a useful option – uncomment if desired
                    // AdditionalChangeMarks = true
                };

                // Compare only the first page of each document using the Page overload
                SideBySidePdfComparer.Compare(doc1.Pages[1], doc2.Pages[1], outputPath, options);
            }

            Console.WriteLine($"Comparison PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
