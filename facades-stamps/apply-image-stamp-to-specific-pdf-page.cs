// Apply Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding a PNG image as a stamp, setting its size,
// applying it to page 62, and saving the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampPng = "stamp.png";
        const string outputPdf = "output.pdf";
        const int pageNumber = 62; // 1‑based page index

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPng))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPng}");
            return;
        }

        try
        {
            // Load the source PDF with PdfFileStamp (Facades API)
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdf);

                // Create a Facades Stamp, bind the PNG image, set size and target page(s)
                Stamp imgStamp = new Stamp();
                imgStamp.BindImage(stampPng);
                imgStamp.SetImageSize(250, 150); // width, height in points
                imgStamp.Pages = new[] { pageNumber };
                imgStamp.IsBackground = false; // place stamp in front of existing content

                // Apply the stamp to the document
                pdfStamp.AddStamp(imgStamp);

                // Save the stamped PDF
                pdfStamp.Save(outputPdf);
            }

            Console.WriteLine($"Stamp applied to page {pageNumber} and saved as '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
