// Resize Specific PDF Pages with Margins Using PdfPageEditor
//
// Shows how to shrink the content of pages 6‑8 by applying 15 % margins with PdfPageEditor and save
// the updated PDF.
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
        const string outputPath = "resized_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Pages to be resized (1‑based indexing)
        int[] pagesToResize = { 6, 7, 8 };

        // 15 % margin on each side → content scale = 1 – 2 × 0.15 = 0.70
        const float zoomFactor = 0.70f;

        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);

            // Specify which pages the editor should work on
            editor.ProcessPages = pagesToResize;

            // Shrink the page content to create margins
            editor.Zoom = zoomFactor;

            // Center the shrunken content so the margins are equal on all sides
            editor.HorizontalAlignment = HorizontalAlignment.Center;
            editor.VerticalAlignmentType = VerticalAlignment.Center;

            // Save the updated PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Pages 6‑8 resized with 15 % margins and saved to '{outputPath}'.");
    }
}
