// Bind Pdf To Pdfcontenteditor Get Stamps On Page 12 Extract Stampinfo.Image Save Image File
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputImagePath = "stamp_page12.png";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF to PdfContentEditor
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        // Page numbers are 1‑based in Aspose.Pdf
        const int pageNumber = 12;
        StampInfo[] stamps = editor.GetStamps(pageNumber);

        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine($"No stamps found on page {pageNumber}.");
            return;
        }

        // Extract the first stamp's image and save it as PNG
        using (Image stampImage = stamps[0].Image)
        {
            stampImage.Save(outputImagePath, ImageFormat.Png);
        }

        Console.WriteLine($"Stamp image saved to '{outputImagePath}'.");
    }
}