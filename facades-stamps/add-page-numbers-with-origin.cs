// Add Page Numbers with Origin to PDF using PdfFileStamp
//
// Demonstrates how to bind a PDF, count its pages, and stamp page numbers at a specific origin
// (50,50) on every page, then save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "numOrigin.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine the total number of pages in the source PDF.
        int totalPages;
        using (Document srcDoc = new Document(inputPath))
        {
            totalPages = srcDoc.Pages.Count;
        }

        // PdfFileStamp implements IDisposable – use using for deterministic disposal.
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Bind the target PDF document.
            pdfStamp.BindPdf(inputPath);

            // StartingNumber defaults to 1, but we set it explicitly for clarity.
            pdfStamp.StartingNumber = 1;

            // Add page numbers to every page. The overload that exists in the
            // Aspose.Pdf version used by the project requires a rotation argument
            // (0 = no rotation).
            pdfStamp.AddPageNumber("Page {0}", 1, totalPages, 50, 50, 0);

            // Save the stamped PDF.
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
