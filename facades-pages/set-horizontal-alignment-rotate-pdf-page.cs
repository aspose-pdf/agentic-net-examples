// Set Horizontal Alignment and Rotate PDF Page
//
// Demonstrates how to use Aspose.Pdf's PdfPageEditor to set the horizontal alignment to left and
// rotate a specific page (page 47) of a PDF, then save the modified document.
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

        // PdfPageEditor implements IDisposable, so wrap it in a using block
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the PDF document
            editor.BindPdf(inputPath);

            // Specify the page(s) to edit – 1‑based indexing
            editor.ProcessPages = new int[] { 47 };

            // Set horizontal alignment to Left for the specified page(s)
            editor.HorizontalAlignment = HorizontalAlignment.Left;

            // Rotate the specified page(s) by 90 degrees (allowed values: 0, 90, 180, 270)
            editor.Rotation = 90;

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Page 47 updated and saved to '{outputPath}'.");
    }
}
