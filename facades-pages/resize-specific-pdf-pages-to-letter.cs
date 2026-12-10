// Resize Specific PDF Pages to Letter Size
//
// Shows how to bind a PDF with PdfPageEditor, select pages 5 and 7, change their size to Letter
// (8.5" x 11"), and save the modified document.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfPageEditor implements IDisposable; use a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Bind the source PDF.
            editor.BindPdf(inputPath);

            // Process only pages 5 and 7.
            editor.ProcessPages = new int[] { 5, 7 };

            // Set the target page size to Letter (8.5" x 11" = 612pt x 792pt).
            editor.PageSize = new PageSize(612, 792);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Pages 5 and 7 resized to Letter and saved as '{outputPath}'.");
    }
}
