// Add Uppercase Roman Numeral Page Numbers with PdfFileStamp
//
// Demonstrates how to bind a PDF with PdfFileStamp, set the numbering style to uppercase Roman
// numerals, add page numbers to the first pages, and save the stamped document.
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
        const string outputPath = "roman123.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a PdfFileStamp instance (facade for stamping operations)
        var stamp = new PdfFileStamp();

        // Bind the target PDF document to the stamp object
        stamp.BindPdf(inputPath);

        // Set the numbering style to uppercase Roman numerals
        stamp.NumberingStyle = NumberingStyle.NumeralsRomanUppercase;
        // Starting number for the first page (optional, default is 1)
        stamp.StartingNumber = 1;

        // Add page numbers. "#" is replaced by the page number.
        // This overload applies the numbering to all pages; the sample assumes the source PDF has at least 3 pages.
        stamp.AddPageNumber("Page #");

        // Save the stamped PDF to the desired output file
        stamp.Save(outputPath);
        stamp.Close();

        Console.WriteLine($"Stamped PDF saved as '{outputPath}'.");
    }
}
