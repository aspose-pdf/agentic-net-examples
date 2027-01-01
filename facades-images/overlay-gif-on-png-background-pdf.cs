// Overlay GIF on PNG Using PdfFileMend (Page 3)
//
// Demonstrates how to bind a PDF with PdfFileMend, add a full‑page PNG as a background, and overlay
// a GIF using CompositingParameters on the third page, then save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Drawing; // for BlendMode and CompositingParameters

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string pngImage = "background.png";
        const string gifImage = "overlay.gif";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf) || !File.Exists(pngImage) || !File.Exists(gifImage))
        {
            Console.Error.WriteLine("One or more required files are missing.");
            return;
        }

        // Load the source PDF to obtain page dimensions (required for full‑page PNG)
        Document srcDoc = new Document(inputPdf);
        if (srcDoc.Pages.Count < 3)
        {
            Console.Error.WriteLine("The source PDF does not contain a page 3.");
            return;
        }
        Page page3 = srcDoc.Pages[3];
        float pageWidth = (float)page3.PageInfo.Width;
        float pageHeight = (float)page3.PageInfo.Height;

        // Bind the PDF to PdfFileMend
        PdfFileMend mend = new PdfFileMend();
        mend.BindPdf(srcDoc);

        // ---------------------------------------------------------------------
        // 1. Add the PNG as the base image on page 3 (covers the whole page).
        // ---------------------------------------------------------------------
        // AddImage(string imagePath, int[] pages, float x, float y, float width, float height)
        mend.AddImage(pngImage, new int[] { 3 }, 0f, 0f, pageWidth, pageHeight);

        // ---------------------------------------------------------------------
        // 2. Overlay the GIF on the same page using CompositingParameters.
        // ---------------------------------------------------------------------
        // Position the GIF 100 points from the left and 150 points from the bottom.
        // Width/Height of 0 keep the original dimensions of the GIF.
        CompositingParameters gifParams = new CompositingParameters(BlendMode.Normal);
        mend.AddImage(gifImage, new int[] { 3 }, 100f, 150f, 0f, 0f, gifParams);

        // Save the modified PDF
        mend.Save(outputPdf);
        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
    }
}
