// Compare Two PDFs Side‑by‑Side Ignoring Spaces
//
// Demonstrates loading two PDF documents, configuring a side‑by‑side comparison to ignore
// whitespace differences, and saving the visual diff as a new PDF.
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
        const string pdf1Path = "first.pdf";
        const string pdf2Path = "second.pdf";
        const string resultPath = "comparison_result.pdf";

        // Verify source files exist
        if (!File.Exists(pdf1Path) || !File.Exists(pdf2Path))
        {
            Console.Error.WriteLine("One or both source PDF files were not found.");
            return;
        }

        // Load the PDFs using the core Document API
        using (Document doc1 = new Document(pdf1Path))
        using (Document doc2 = new Document(pdf2Path))
        {
            // Configure side‑by‑side comparison to ignore whitespace differences
            var options = new SideBySideComparisonOptions
            {
                ComparisonMode = ComparisonMode.IgnoreSpaces,
                AdditionalChangeMarks = true // optional visual aid
            };

            // Perform the visual diff and save the result as a PDF
            SideBySidePdfComparer.Compare(doc1, doc2, resultPath, options);
        }

        Console.WriteLine($"Comparison PDF saved to '{resultPath}'.");
    }
}
