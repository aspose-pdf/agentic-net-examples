// Apply Image Stamp to Specific PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, create an ImageStamp, place it as a foreground stamp on
// pages 1, 3, and 5, and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampImg = "stamp.png";
        const string outputPdf = "stamped_output.pdf";

        // ------------------------------------------------------------
        // Ensure a source PDF exists – create a minimal one‑page PDF
        // if the file is missing. This makes the example self‑contained.
        // ------------------------------------------------------------
        if (!File.Exists(inputPdf))
        {
            using var placeholder = new Document();
            placeholder.Pages.Add();
            placeholder.Save(inputPdf);
        }

        // ------------------------------------------------------------
        // Ensure a stamp image exists – generate a simple PNG on the fly
        // when the file is missing. Aspose.Pdf works with any image format.
        // ------------------------------------------------------------
        if (!File.Exists(stampImg))
        {
            using var bmp = new Bitmap(120, 60);
            using var g = Graphics.FromImage(bmp);
            g.Clear(System.Drawing.Color.LightGray);
            g.DrawString(
                "Stamp",
                new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold),
                System.Drawing.Brushes.Black,
                new PointF(10, 20));
            bmp.Save(stampImg, System.Drawing.Imaging.ImageFormat.Png);
        }

        // Load the PDF document
        var doc = new Document(inputPdf);

        // Configure the image stamp – Background = false places it in the foreground
        var imgStamp = new ImageStamp(stampImg)
        {
            Background = false,                     // foreground
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center
        };

        // Apply the stamp to pages 1, 3, and 5 (if they exist)
        int[] targetPages = { 1, 3, 5 };
        foreach (int pageNumber in targetPages)
        {
            if (pageNumber <= doc.Pages.Count)
                doc.Pages[pageNumber].AddStamp(imgStamp);
        }

        // Save the stamped PDF
        doc.Save(outputPdf);
    }
}
