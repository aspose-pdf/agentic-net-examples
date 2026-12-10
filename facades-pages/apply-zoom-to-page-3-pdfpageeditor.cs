// Apply Zoom to Page 3 Using PdfPageEditor
//
// Shows how to load a PDF with PdfPageEditor, select page 3, set a zoom factor of 1.3, and save the
// updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document into PdfPageEditor
        using (PdfPageEditor pageEditor = new PdfPageEditor())
        {
            pageEditor.BindPdf(inputPath);

            // Target page 3 (1‑based indexing)
            pageEditor.ProcessPages = new int[] { 3 };

            // Apply a zoom factor of 1.3 to the selected page(s)
            pageEditor.Zoom = 1.3f;

            // NOTE: Recent versions of Aspose.Pdf no longer expose a direct
            // method to shift the page origin (e.g., SetPageTransformation).
            // If an origin shift is required, it must be performed via the
            // Document object model (adjusting MediaBox/CropBox) or by using
            // the PdfFileStamp/Stamp facades. The code below demonstrates the
            // supported way to apply zoom using PdfPageEditor.

            // Save the updated PDF
            pageEditor.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
