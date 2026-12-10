// Extract Stamp Images from a PDF Page
//
// Demonstrates how to bind a PDF with PdfContentEditor, retrieve stamp objects on a specific page,
// extract their Image property, and save each stamp as a PNG file.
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
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF into PdfContentEditor (no using – PdfContentEditor is not IDisposable)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        // Page numbers are 1‑based; retrieve stamps on page 15
        StampInfo[] stamps = editor.GetStamps(15);

        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine("No stamps found on page 15.");
        }
        else
        {
            for (int i = 0; i < stamps.Length; i++)
            {
                Image img = stamps[i].Image; // System.Drawing.Image
                if (img != null)
                {
                    string outPath = Path.Combine(outputDir, $"stamp_page15_{i + 1}.png");
                    img.Save(outPath, ImageFormat.Png); // Save as PNG
                    img.Dispose(); // Release GDI+ resources
                    Console.WriteLine($"Saved stamp image to {outPath}");
                }
            }
        }

        // No explicit disposal needed for PdfContentEditor
    }
}