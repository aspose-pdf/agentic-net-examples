// Add Roman Uppercase Page Numbers to PDF
//
// Shows how to bind a PDF, set the numbering style to uppercase Roman numerals, add page numbers to
// every page, and save the stamped document.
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
        const string outputPath = "romanAll.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Optional: get total page count (not required for AddPageNumber which applies to all pages by default)
        var doc = new Document(inputPath);
        int totalPages = doc.Pages.Count; // can be used for custom logic if needed

        using (var stamp = new PdfFileStamp())
        {
            // Bind the source PDF document
            stamp.BindPdf(inputPath);

            // Configure Roman‑uppercase numbering style
            stamp.NumberingStyle = NumberingStyle.NumeralsRomanUppercase;
            stamp.StartingNumber = 1;

            // Add page numbers to all pages. "#" is replaced by the page number.
            stamp.AddPageNumber("Page #");

            // Save the stamped PDF
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Roman-numbered PDF saved to '{outputPath}'.");
    }
}
