// Extract Stamp Images from a PDF Page
//
// Shows how to bind a PDF with PdfContentEditor, retrieve all stamps on a given page, and save each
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
        const string pdfPath = "input.pdf";
        const string outputDir = "Stamps";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Bind the PDF to PdfContentEditor
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        // Get all stamps on page 5 (pages are 1‑based)
        StampInfo[] stamps = editor.GetStamps(5);
        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine("No stamps found on page 5.");
            return;
        }

        // Extract each stamp image and save it to a file
        for (int i = 0; i < stamps.Length; i++)
        {
            // Fully qualify to avoid ambiguity between System.Drawing.Image and Aspose.Pdf.Image
            System.Drawing.Image sysImg = stamps[i].Image;
            if (sysImg != null)
            {
                string outPath = Path.Combine(outputDir, $"stamp_page5_{i + 1}.png");
                // Save the System.Drawing.Image directly to a PNG file
                sysImg.Save(outPath, ImageFormat.Png);
                Console.WriteLine($"Saved stamp image to '{outPath}'.");
            }
        }
    }
}
