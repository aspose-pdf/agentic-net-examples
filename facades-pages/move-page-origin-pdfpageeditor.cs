// Move Page Origin Using PdfPageEditor
//
// Demonstrates how to shift the origin of a specific PDF page (page 24) by using
// Aspose.Pdf.Facades.PdfPageEditor with GetPages, ProcessPages, and MovePosition, then saving the
// result.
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
        const string outputPath = "output_moved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the PDF document.
            editor.BindPdf(inputPath);

            // Verify that the requested page exists.
            int totalPages = editor.GetPages();
            const int targetPage = 24; // 1‑based index
            if (targetPage > totalPages)
            {
                Console.Error.WriteLine($"Document contains only {totalPages} pages; cannot process page {targetPage}.");
                return;
            }

            // Select the page to edit via ProcessPages (1‑based indexing).
            editor.ProcessPages = new[] { targetPage };

            // Shift the origin of the selected page by (10, 20).
            editor.MovePosition(10f, 20f);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Page 24 origin moved and saved to '{outputPath}'.");
    }
}
