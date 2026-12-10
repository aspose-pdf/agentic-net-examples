// Extract Stamp Images from a PDF Page
//
// Shows how to bind a PDF with PdfContentEditor, retrieve stamps on a specific page, and save each
// stamp's image as a PNG file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "Stamps";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Bind the PDF to PdfContentEditor
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPdf);

        // Page numbers are 1‑based; retrieve stamps on page 11
        const int pageNumber = 11;
        StampInfo[] stamps = editor.GetStamps(pageNumber);

        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine($"No stamps found on page {pageNumber}.");
        }
        else
        {
            for (int i = 0; i < stamps.Length; i++)
            {
                // Fully qualify the Image type to avoid ambiguity with Aspose.Pdf.Image
                System.Drawing.Image img = stamps[i].Image;
                if (img != null)
                {
                    string outPath = Path.Combine(outputDir, $"stamp_page{pageNumber}_{i + 1}.png");
                    img.Save(outPath, ImageFormat.Png);
                    Console.WriteLine($"Saved stamp image to '{outPath}'.");
                }
            }
        }

        // No need to dispose PdfContentEditor (it does not implement IDisposable)
    }
}
