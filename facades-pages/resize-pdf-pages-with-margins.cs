// Resize PDF Pages with Margins Using PdfPageEditor
//
// Shows how to load a PDF, select pages 4‑6, apply a 12 % margin by scaling the page content with
// PdfPageEditor, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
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

        const float marginPercent = 0.12f;               // 12 % margin on each side
        float zoom = 1f - 2 * marginPercent;            // content size after applying margins (0.76)

        using (var editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);
            editor.ProcessPages = new int[] { 4, 5, 6 }; // 1‑based page numbers
            editor.Zoom = zoom;                         // scale content to fit margins
            editor.HorizontalAlignment = HorizontalAlignment.Center; // equal left/right margins
            editor.VerticalAlignmentType = VerticalAlignment.Center; // equal top/bottom margins
            editor.Save(outputPath);
        }

        Console.WriteLine($"Resized pages 4‑6 with {marginPercent * 100}% margins saved to '{outputPath}'.");
    }
}
