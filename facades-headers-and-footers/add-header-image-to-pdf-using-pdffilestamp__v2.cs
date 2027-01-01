// Add Header Image to PDF Using PdfFileStamp
//
// Demonstrates how to bind a PDF, add a header image from a TIFF file via FileStream with a top
// margin, and save the result using Aspose.Pdf.Facades.PdfFileStamp.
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
        const string headerImage = "header2.tiff";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(headerImage))
        {
            Console.Error.WriteLine($"Header image not found: {headerImage}");
            return;
        }

        // Create PdfFileStamp instance (does not implement IDisposable)
        PdfFileStamp stamp = new PdfFileStamp();

        // Bind the source PDF document
        stamp.BindPdf(inputPdf);

        // Add header image from a FileStream with a top margin of 6 units
        using (FileStream imgStream = File.OpenRead(headerImage))
        {
            stamp.AddHeader(imgStream, 6);
        }

        // Save the stamped PDF to the output path
        stamp.Save(outputPdf);

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}