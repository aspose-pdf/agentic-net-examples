// Add Roman Uppercase Page Numbers with Origin to PDF
//
// Demonstrates how to bind a PDF with PdfFileStamp, set Roman‑uppercase page numbering, specify an
// origin point, and save the stamped document.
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
        const string outputPath = "romanOrigin.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Use PdfFileStamp to add Roman‑uppercase page numbers at the specified origin.
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            stamp.BindPdf(inputPath);
            // Set the numbering style to Roman uppercase.
            stamp.NumberingStyle = NumberingStyle.NumeralsRomanUppercase;
            // Optional: define the first page number.
            stamp.StartingNumber = 1;
            // Add the page number. "#" is replaced by the actual page number.
            stamp.AddPageNumber("#", 200f, 200f);
            // Save the stamped document.
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
