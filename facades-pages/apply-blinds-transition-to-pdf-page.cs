// Apply Blinds Transition to a PDF Page
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfPageEditor to set a page transition (Blinds effect)
// with a 5‑second duration on page 17 of a PDF and save the result.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the source PDF.
            editor.BindPdf(inputPath);

            // Select the page(s) to edit – PdfPageEditor uses 1‑based indexing.
            editor.ProcessPages = new int[] { 17 };

            // Transition type 2 corresponds to the "Blinds" effect.
            // Older Aspose.Pdf versions expose this as an integer, not an enum.
            editor.TransitionType = 2;          // integer value for Blinds
            editor.TransitionDuration = 5;      // duration in seconds

            // Apply the pending changes to the selected pages.
            editor.ApplyChanges();

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Transition applied and saved to '{outputPath}'.");
    }
}
