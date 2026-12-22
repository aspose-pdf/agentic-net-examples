// Redact Area on PDF Page Using PdfAnnotationEditor
//
// Loads a PDF, binds it to PdfAnnotationEditor, redacts a rectangular region on the first page with
// the default black color, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // Needed for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "redacted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor implements IDisposable, so wrap it in a using block.
            using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
            {
                // Bind the existing PDF file.
                editor.BindPdf(inputPath);

                // Define the rectangle to redact on page 1.
                // Aspose.Pdf.Rectangle is 1‑based for pages; coordinates are in points.
                // Here we redact a region from (100, 500) to (300, 550).
                Aspose.Pdf.Rectangle redactRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

                // Redact the area with the default color (black).
                // The RedactArea method expects a System.Drawing.Color.
                editor.RedactArea(1, redactRect, System.Drawing.Color.Black);

                // Save the modified PDF.
                editor.Save(outputPath);
            }

            Console.WriteLine($"Redacted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
