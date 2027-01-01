// Add Header Image to PDF Using PdfFileStamp
//
// Demonstrates how to bind an existing PDF, add a header image from a TIFF file with a top margin
// of 6 points using PdfFileStamp, and save the stamped document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string headerImagePath = "header1.tiff";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(headerImagePath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImagePath}");
            return;
        }

        // PdfFileStamp implements IDisposable
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            // Bind the source PDF
            stamp.BindPdf(inputPdf);

            // Add the image as a header on every page.
            // pageNumber = 0 applies the header to all pages.
            // leftMargin = 0, topMargin = 6 points.
            stamp.AddHeader(headerImagePath, 0, 0, 6);

            // Save the stamped PDF
            stamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
