// Add BMP Image Stamp to a Specific PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, creating an ImageStamp from a BMP file, positioning
// it at the horizontal center of page 50, and saving the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string bmpImage = "stamp.bmp";
        const string outputPdf = "output.pdf";
        const int pageIndex = 50; // 1‑based page number

        // Validate input files
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bmpImage))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpImage}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Load the PDF and determine the width of the target page (page 50).
        // ------------------------------------------------------------
        Document doc = new Document(inputPdf);
        if (pageIndex < 1 || pageIndex > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageIndex} is out of range. PDF has {doc.Pages.Count} pages.");
            return;
        }
        double pageWidth = doc.Pages[pageIndex].PageInfo.Width;

        // ------------------------------------------------------------
        // 2. Create a Drawing.ImageStamp, bind the BMP, and position it.
        // ------------------------------------------------------------
        ImageStamp imgStamp = new ImageStamp(bmpImage)
        {
            Background = false,               // place stamp in foreground (over content)
            XIndent = pageWidth / 2.0,        // origin X = pageWidth/2
            YIndent = 0.0                     // origin Y = 0 (bottom edge)
        };

        // ------------------------------------------------------------
        // 3. Apply the stamp to the specific page and save.
        // ------------------------------------------------------------
        doc.Pages[pageIndex].AddStamp(imgStamp);
        doc.Save(outputPdf);

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
