// Add Page Numbers Starting at Zero to PDF
//
// Shows how to bind a PDF with PdfFileStamp, add page numbers that start from 0 on every page, and
// save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "numStart0.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileStamp applies to all pages by default.
        // Use AddPageNumber (not AddPageNumberStamp) to add page numbers.
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            stamp.BindPdf(inputPath);
            // "{0}" will be replaced by the page number. Starting number is 0.
            stamp.AddPageNumber("{0}", 0);
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
