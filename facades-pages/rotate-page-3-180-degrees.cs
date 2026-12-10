// Rotate Specific PDF Page by 180 Degrees
//
// Shows how to rotate page 3 of a PDF by 180° using Aspose.Pdf.Facades.PdfPageEditor and save the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated_page3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF, specify the page to process, set the rotation, and save.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);
            // ProcessPages uses 1‑based indexing.
            editor.ProcessPages = new int[] { 3 };
            // Rotation accepts 0, 90, 180, 270 (degrees).
            editor.Rotation = 180;
            editor.Save(outputPath);
        }

        Console.WriteLine($"Page 3 rotated 180° and saved to '{outputPath}'.");
    }
}
