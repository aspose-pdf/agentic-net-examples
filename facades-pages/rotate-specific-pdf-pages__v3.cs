// Rotate Specific PDF Pages Using PdfPageEditor
//
// Demonstrates how to rotate selected pages (4, 6, 8) of a PDF by 270 degrees using the
// Aspose.Pdf.Facades PdfPageEditor and save the result.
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
        const string outputPath = "rotated_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and rotate specific pages using PdfPageEditor (Facades API)
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Bind the source PDF
            editor.BindPdf(inputPath);

            // Define per‑page rotation (degrees: 0, 90, 180, 270)
            editor.PageRotations = new Dictionary<int, int>
            {
                { 4, 270 },
                { 6, 270 },
                { 8, 270 }
            };

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Pages rotated and saved to '{outputPath}'.");
    }
}
