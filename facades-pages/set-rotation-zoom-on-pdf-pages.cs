// Set Rotation and Zoom on Specific PDF Pages
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfPageEditor to set rotation to 0° and zoom to 100%
// for pages 64‑66 of a PDF and save the result.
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

        // PdfPageEditor implements IDisposable, so wrap it in a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the PDF document.
            editor.BindPdf(inputPath);

            // Specify the pages we want to edit (1‑based indexing).
            editor.ProcessPages = new int[] { 64, 65, 66 };

            // Set rotation to 0 degrees (no rotation) and zoom to 100% (1.0).
            editor.Rotation = 0;          // valid values: 0, 90, 180, 270
            editor.Zoom = 1.0f;           // Zoom is a float, use the 'f' suffix

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Pages 64‑66 updated and saved to '{outputPath}'.");
    }
}
