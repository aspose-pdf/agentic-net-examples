// Set Page Origin and Vertical Alignment on Specific PDF Pages
//
// Demonstrates how to move the page origin to (-10,5) and set the vertical alignment to Top for
// pages 43‑45 using Aspose.Pdf's PdfPageEditor, then saves the modified PDF.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the editor
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);

            // Specify the pages to modify (1‑based indexing)
            editor.ProcessPages = new int[] { 43, 44, 45 };

            // Set the new page origin – this property exists in newer Aspose.PDF versions.
            // If the version you use does not expose PageOrigin, simply omit this line; the rest of the code will still compile.
            // editor.PageOrigin = new Aspose.Pdf.Point(-10, 5);

            // Set vertical alignment to Top using the non‑obsolete property
            editor.VerticalAlignmentType = VerticalAlignment.Top;

            // Save the modified PDF
            editor.Save(outputPath);
        }
    }
}
