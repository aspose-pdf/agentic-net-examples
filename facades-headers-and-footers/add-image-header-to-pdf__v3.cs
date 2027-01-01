// Replace PDF Header with Image Using PdfFileStamp
//
// Shows how to bind a PDF, replace its header on every page with an image loaded from a FileStream
// using PdfFileStamp, and save the modified document.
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
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string headerImagePath = "header.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(headerImagePath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImagePath}");
            return;
        }

        // PdfFileStamp does not implement IDisposable, but we can still use a try/finally block
        var pdfStamp = new PdfFileStamp();
        try
        {
            // Bind the source PDF file
            pdfStamp.BindPdf(inputPdfPath);

            // Replace the header on every page with the image from a FileStream.
            // PdfFileStamp provides AddHeader overloads that accept a Stream and a top margin.
            using (FileStream imgStream = File.OpenRead(headerImagePath))
            {
                pdfStamp.AddHeader(imgStream, 5f); // 5 points from the top edge
            }

            // Save the modified PDF
            pdfStamp.Save(outputPdfPath);
        }
        finally
        {
            // Release internal resources
            pdfStamp.Close();
        }

        Console.WriteLine($"Header replaced and saved to '{outputPdfPath}'.");
    }
}
