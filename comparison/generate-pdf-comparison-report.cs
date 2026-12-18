// Generate PDF Comparison Report
//
// Loads two PDF files, compares them using Aspose.Pdf's GraphicalPdfComparer, and saves a visual
// comparison report as a new PDF.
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
        const string pdfPath1   = "first.pdf";
        const string pdfPath2   = "second.pdf";
        const string reportPath = "comparison_report.pdf";

        // Verify that both source PDFs exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        try
        {
            // Load the two PDFs inside using blocks for deterministic disposal
            using (Document doc1 = new Document(pdfPath1))
            using (Document doc2 = new Document(pdfPath2))
            {
                // Create the comparer instance
                GraphicalPdfComparer comparer = new GraphicalPdfComparer();

                // Generate a comparison report and save it directly to the specified path
                comparer.CompareDocumentsToPdf(doc1, doc2, reportPath);
            }

            Console.WriteLine($"Comparison report saved to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
