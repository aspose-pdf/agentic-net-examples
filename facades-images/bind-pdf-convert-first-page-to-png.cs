// Bind PDF and Export First Page as PNG
//
// Demonstrates how to bind a PDF using PdfFileMend, then convert its first page to a PNG image with
// PdfConverter and save the image file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string boundPdf = "bound_output.pdf";
        const string outputPng = "page1.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Bind the PDF using PdfFileMend (does not implement IDisposable)
        var mend = new PdfFileMend();
        mend.BindPdf(inputPdf);
        mend.Save(boundPdf);

        // Convert the first page to a PNG image using PdfConverter
        using (var converter = new PdfConverter())
        {
            // Bind the *bound* PDF (or the original if you prefer)
            converter.BindPdf(boundPdf);
            converter.StartPage = 1;
            converter.EndPage = 1;
            converter.Resolution = new Resolution(150); // DPI
            converter.DoConvert();

            // Save the first page as PNG
            converter.GetNextImage(outputPng, ImageFormat.Png);
        }

        Console.WriteLine($"Page 1 saved as PNG: {outputPng}");
    }
}
