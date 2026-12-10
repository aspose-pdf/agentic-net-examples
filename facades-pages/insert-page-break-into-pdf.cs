// Insert Page Break at Specific Position in PDF
//
// Demonstrates how to add a page break at a given page index and vertical position using
// Aspose.Pdf.Facades.PdfFileEditor and save the modified document.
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
        const string outputPath = "output_with_break.pdf";
        const int    pageIndex  = 5;    // 1‑based page number where the break will be inserted
        const double yPosition  = 300; // vertical position (in points) from the bottom of the page

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
        var editor = new PdfFileEditor();

        // AddPageBreak expects an array of PageBreak objects.
        // Create a single PageBreak for the requested page and position.
        var breaks = new[] { new PdfFileEditor.PageBreak(pageIndex, yPosition) };
        editor.AddPageBreak(inputPath, outputPath, breaks);

        Console.WriteLine($"Inserted page break at page {pageIndex}, Y={yPosition}. Saved to '{outputPath}'.");
    }
}
