// Add Roman Numeral Page Numbers to PDF Pages
//
// Shows how to bind a PDF, obtain its page count, and stamp uppercase Roman numeral page numbers on
// a selected page range using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "romanSelNum.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Get the total number of pages using PdfFileInfo (PdfFileStamp has no GetPageCount)
        int pageCount;
        using (var info = new PdfFileInfo(inputPath))
        {
            pageCount = info.NumberOfPages;
        }

        // Bind the PDF, add Roman numeral page numbers, and save
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Load the target PDF
            pdfStamp.BindPdf(inputPath);

            // Add page numbers to all pages using Uppercase Roman numerals
            // "%s" is the placeholder for the page number
            pdfStamp.AddPageNumber(
                "%s",          // format string
                1,              // start page
                pageCount,      // end page
                1,              // starting number
                1,              // increment
                (float)NumberingStyle.NumeralsRomanUppercase // Roman uppercase style (cast to float for older API versions)
            );

            // Save the stamped PDF
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
