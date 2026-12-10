using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdfPath = "source.pdf";        // original document
        const string watermarkPdfPath = "watermark.pdf"; // PDF containing the watermark (single page)
        const string outputPdfPath = "combined.pdf";    // result with watermark appended

        // Verify that input files exist
        if (!File.Exists(sourcePdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdfPath}");
            return;
        }
        if (!File.Exists(watermarkPdfPath))
        {
            Console.Error.WriteLine($"Watermark PDF not found: {watermarkPdfPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Use Concatenate (available in all recent Aspose.PDF versions) to merge the source PDF
            // and the watermark PDF (single‑page) into a new file.
            editor.Concatenate(new[] { sourcePdfPath, watermarkPdfPath }, outputPdfPath);

            Console.WriteLine($"Watermark appended successfully. Output saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF append: {ex.Message}");
        }
    }
}
