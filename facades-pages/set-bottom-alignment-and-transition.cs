// Set Bottom Alignment and Transition on PDF Page
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfPageEditor to set the vertical alignment to Bottom
// and apply a page transition of type 2 on a specific page, then save the updated PDF.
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

        // PdfPageEditor supports IDisposable, so we use a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the source PDF.
            editor.BindPdf(inputPath);

            // Select the page to modify (1‑based indexing).
            editor.ProcessPages = new int[] { 36 };

            // Set vertical alignment to Bottom.
            editor.VerticalAlignmentType = VerticalAlignment.Bottom;

            // Set transition type to 2 (integer value of the desired style).
            editor.TransitionType = 2;
            // Optional: define transition duration (seconds).
            editor.TransitionDuration = 1;

            // Apply the changes and save the document.
            editor.ApplyChanges();
            editor.Save(outputPath);
        }

        Console.WriteLine($"Page 36 updated and saved to '{outputPath}'.");
    }
}
