// Rotate Specific PDF Page Using PdfPageEditor
//
// Shows how to rotate page 33 of a PDF by 270 degrees with Aspose.Pdf.Facades.PdfPageEditor and
// save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated_page33.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Use PdfPageEditor to rotate a specific page
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);

            // Set rotation for page 33 (1‑based index) to 270°
            editor.PageRotations = new Dictionary<int, int>
            {
                { 33, 270 }
            };

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Page 33 rotated and saved to '{outputPath}'.");
    }
}
