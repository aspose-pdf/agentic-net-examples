// Resize Specific PDF Pages to Letter Size
//
// Shows how to load a PDF, select pages 8‑10 with PdfPageEditor, set their size to Letter (8.5" x
// 11"), and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // for PageSize class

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

        // Use PdfPageEditor to modify specific pages
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the PDF document
            editor.BindPdf(inputPath);

            // Specify the pages to affect (1‑based indexing)
            editor.ProcessPages = new int[] { 8, 9, 10 };

            // Set the desired page size (Letter = 8.5" x 11" => 612 x 792 points)
            editor.PageSize = new PageSize(612, 792);

            // Save the modified PDF – changes are applied automatically for the pages in ProcessPages
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
