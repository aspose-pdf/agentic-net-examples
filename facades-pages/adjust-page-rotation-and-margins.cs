// Adjust Page Rotation and Margins Using PdfPageEditor
//
// Demonstrates how to set a specific PDF page's rotation to 0° and apply 5‑point margins using
// Aspose.Pdf's PdfPageEditor and MarginInfo classes.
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
        const string outputPath = "adjusted15.pdf";
        const int targetPage = 15;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF to be able to validate the page number and later set margins.
        var doc = new Document(inputPath);
        if (targetPage < 1 || targetPage > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {targetPage} is out of range. Document has {doc.Pages.Count} pages.");
            return;
        }

        // ------------------------------------------------------------
        // 1. Set rotation of page 15 to 0° using PdfPageEditor.
        // ------------------------------------------------------------
        using (var editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);
            // Specify the page(s) to affect – 1‑based indexing.
            editor.ProcessPages = new[] { targetPage };
            // Rotation accepts 0, 90, 180 or 270 (degrees).
            editor.Rotation = 0;

            // Save the edited PDF to a memory stream so we can continue working
            // with the same Document instance without touching the file system.
            using (var ms = new MemoryStream())
            {
                editor.Save(ms);
                ms.Position = 0;
                doc = new Document(ms);
            }
        }

        // ------------------------------------------------------------
        // 2. Adjust margins of page 15 to 5 points on each side.
        // ------------------------------------------------------------
        var margins = new MarginInfo
        {
            Top = 5,
            Bottom = 5,
            Left = 5,
            Right = 5
        };
        doc.Pages[targetPage].PageInfo.Margin = margins;

        // ------------------------------------------------------------
        // 3. Save the final PDF.
        // ------------------------------------------------------------
        doc.Save(outputPath);
        Console.WriteLine($"Page {targetPage} rotation set to 0° and margins set to 5 points. Saved as '{outputPath}'.");
    }
}
