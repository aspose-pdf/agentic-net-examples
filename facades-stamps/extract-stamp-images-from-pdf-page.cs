// Extract Stamp Images from a PDF Page
//
// Shows how to bind a PDF with PdfContentEditor, retrieve stamps on page 3, and save each stamp's
// image as a PNG file.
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
        const string outputDir = "Stamps";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Bind the PDF to PdfContentEditor (PdfContentEditor is not IDisposable)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        // Page numbers are 1‑based; retrieve stamps on page 3
        StampInfo[] stamps = editor.GetStamps(3);
        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine("No stamps found on page 3.");
            return;
        }

        int index = 1;
        foreach (StampInfo stamp in stamps)
        {
            // StampInfo.Image returns a System.Drawing.Image
            if (stamp.Image != null)
            {
                string outPath = Path.Combine(outputDir, $"stamp_page3_{index}.png");
                stamp.Image.Save(outPath, ImageFormat.Png);
                Console.WriteLine($"Saved stamp image to {outPath}");
            }
            else
            {
                Console.WriteLine($"Stamp {index} has no image.");
            }
            index++;
        }

        // No explicit disposal needed for PdfContentEditor
    }
}