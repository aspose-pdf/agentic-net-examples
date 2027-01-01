// Add Image Header to PDF Using PdfFileStamp
//
// Shows how to bind an existing PDF, insert an image header from a FileStream with a top margin,
// and save the stamped document using Aspose.Pdf.Facades.PdfFileStamp.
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
        const string logoPath = "logo.png";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(logoPath))
        {
            Console.Error.WriteLine($"Logo image not found: {logoPath}");
            return;
        }

        // PdfFileStamp implements IDisposable; use using for deterministic disposal.
        using (PdfFileStamp stamper = new PdfFileStamp())
        {
            // Bind the source PDF.
            stamper.BindPdf(inputPdf);

            // Add image header from a FileStream with a top margin of 25 points.
            using (FileStream imgStream = File.OpenRead(logoPath))
            {
                // Correct method: AddHeader (image overload) – not AddImageHeader.
                stamper.AddHeader(imgStream, 25f);
            }

            // Save the stamped PDF.
            stamper.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
