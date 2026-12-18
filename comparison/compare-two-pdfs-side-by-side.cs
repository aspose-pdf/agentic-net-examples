// Side-by-Side PDF Comparison
//
// Demonstrates loading two PDF files, performing a side‑by‑side comparison with default options
// using Aspose.Pdf, and saving the comparison result to a new PDF file.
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

        // Load both PDFs inside using blocks for deterministic disposal.
        using (Document doc1 = new Document(firstPdf))
        using (Document doc2 = new Document(secondPdf))
        {
            // Perform side‑by‑side comparison with default options.
            var options = new SideBySideComparisonOptions(); // default options
            SideBySidePdfComparer.Compare(doc1, doc2, outputPdf, options);
        }

        Console.WriteLine($"Side‑by‑side comparison saved to '{outputPdf}'.");
    }
}
