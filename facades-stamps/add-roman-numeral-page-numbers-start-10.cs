// Add Roman Numeral Page Numbers Starting at 10
//
// Shows how to bind a PDF with PdfFileStamp, set the starting page number to 10, use uppercase
// Roman numeral numbering, add page numbers to all pages, and save the stamped PDF.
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
        // Paths for the source PDF and the output PDF
        const string inputPath = "input.pdf";
        const string outputPath = "romanStart10.pdf";

        // Verify that the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the document to obtain the total page count (PdfFileStamp does not expose it)
        Document pdfDoc = new Document(inputPath);
        int totalPages = pdfDoc.Pages.Count;

        // Use a using‑statement because PdfFileStamp implements IDisposable in recent versions
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            // Bind the target PDF to the stamp object
            stamp.BindPdf(inputPath);

            // Set the starting page number to 10
            stamp.StartingNumber = 10;

            // Use uppercase Roman numerals for the page numbers
            stamp.NumberingStyle = NumberingStyle.NumeralsRomanUppercase;

            // Add page numbers to all pages. The overload takes only three arguments:
            // format, startPage, endPage. The starting number is already set via StartingNumber.
            stamp.AddPageNumber("{0}", 1, totalPages);

            // Save the stamped PDF
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
