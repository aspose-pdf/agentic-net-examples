// Batch Rotate Specific PDF Pages
//
// Shows how to rotate selected pages of a PDF using PdfPageEditor by assigning page numbers to
// rotation angles and saving the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the source PDF
            PdfPageEditor editor = new PdfPageEditor();
            editor.BindPdf(inputPath);

            // Specify per‑page rotations (degrees). Page numbers are 1‑based.
            editor.PageRotations = new Dictionary<int, int>
            {
                { 7, 90 },   // rotate page 7 by 90°
                { 9, 180 }   // rotate page 9 by 180°
            };

            // Save the result
            editor.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
    }
}
