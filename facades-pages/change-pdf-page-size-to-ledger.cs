// Change PDF Page Size to Ledger on Specific Page
//
// Shows how to load a PDF with Aspose.Pdf, verify it has at least 20 pages, set page 20 to Ledger
// dimensions, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdfDocument = new Document(inputPath);

        // Verify that the document contains at least 20 pages
        if (pdfDocument.Pages.Count < 20)
        {
            Console.Error.WriteLine("The document does not contain 20 pages.");
            return;
        }

        // Ledger size = 14" x 8.5" (width x height) in points (1 inch = 72 points)
        const float ledgerWidth = 14f * 72f;   // 1008 points
        const float ledgerHeight = 8.5f * 72f; // 612 points

        // Change the size of page 20
        Page page20 = pdfDocument.Pages[20];
        page20.SetPageSize(ledgerWidth, ledgerHeight);

        // Save the modified PDF
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Page 20 size changed to Ledger and saved as '{outputPath}'.");
    }
}
