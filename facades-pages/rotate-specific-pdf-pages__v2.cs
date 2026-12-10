// Rotate Specific PDF Pages Using PdfPageEditor
//
// Shows how to rotate selected pages (pages 2 and 5) of a PDF by 90 degrees with
// Aspose.Pdf.Facades.PdfPageEditor and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor provides page‑level operations such as rotation.
        // It implements IDisposable, so wrap it in a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the source PDF.
            editor.BindPdf(inputPath);

            // Rotate specific pages (1‑based indexing) by 90°.
            // The PageRotations dictionary maps page numbers to rotation angles (0, 90, 180, 270).
            editor.PageRotations = new Dictionary<int, int>
            {
                { 2, 90 }, // page 2
                { 5, 90 }  // page 5
            };

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Pages 2 and 5 rotated. Saved to '{outputPath}'.");
    }
}
