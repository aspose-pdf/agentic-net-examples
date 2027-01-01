// Add Image Footer to PDF Using PdfFileStamp
//
// Demonstrates how to bind a PDF with PdfFileStamp, add an image footer from a file stream with a
// 40‑point bottom margin, and save the modified document.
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
        const string imagePath = "signature.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Use PdfFileStamp (the modern Facade API) to add an image footer.
        using (var stamper = new PdfFileStamp())
        {
            stamper.BindPdf(inputPdf);

            // Add the image as a footer with a 40‑point bottom margin.
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                stamper.AddFooter(imgStream, 40f);
            }

            stamper.Save(outputPdf);
        }
    }
}
