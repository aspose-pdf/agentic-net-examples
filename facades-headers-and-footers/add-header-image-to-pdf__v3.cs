// Add Header Image to PDF Using PdfFileStamp
//
// Demonstrates how to bind an existing PDF, insert a header image from a BMP file via a FileStream
// with a top margin, and save the stamped document using Aspose.Pdf.Facades.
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
        const string inputPdf  = "input.pdf";
        const string outputPdf = "output.pdf";
        const string logoPath  = "company_logo.bmp";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(logoPath))
        {
            Console.Error.WriteLine($"Header image not found: {logoPath}");
            return;
        }

        // PdfFileStamp implements IDisposable – wrap in using for deterministic cleanup
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            // Bind the source PDF document
            stamp.BindPdf(inputPdf);

            // Add the header image from a FileStream with a top margin of 12 points
            using (FileStream imgStream = File.OpenRead(logoPath))
            {
                stamp.AddHeader(imgStream, 12);
            }

            // Save the stamped PDF to the output path
            stamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}