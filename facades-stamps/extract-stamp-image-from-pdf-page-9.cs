// Extract Stamp Image from PDF Page 9
//
// Demonstrates how to bind a PDF with PdfContentEditor, retrieve stamp annotations on a specific
// page, and save the stamp's image to a PNG file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades; // StampInfo lives directly in this namespace
using Aspose.Pdf; // for PdfFileInfo

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputImagePath = "stamp_page9.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF to PdfContentEditor (PdfContentEditor does not implement IDisposable)
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPdfPath);

        // Get the total page count via PdfFileInfo (PdfContentEditor has no GetPageCount method)
        int pageCount;
        using (var info = new PdfFileInfo(inputPdfPath))
        {
            pageCount = info.NumberOfPages;
        }

        // Verify that page 9 exists
        if (pageCount < 9)
        {
            Console.Error.WriteLine($"The document has only {pageCount} pages; page 9 does not exist.");
            editor.Close();
            return;
        }

        // Retrieve all stamp annotations on page 9
        StampInfo[] stamps = editor.GetStamps(9);
        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine("No stamps found on page 9.");
            editor.Close();
            return;
        }

        // Extract the image from the first stamp (or iterate as needed)
        StampInfo stamp = stamps[0];
        // Fully qualify System.Drawing.Image to avoid ambiguity with Aspose.Pdf.Image
        using (System.Drawing.Image img = stamp.Image)
        {
            img.Save(outputImagePath, ImageFormat.Png);
        }

        Console.WriteLine($"Stamp image saved to '{outputImagePath}'.");

        // Clean‑up the editor
        editor.Close();
    }
}
