// Apply Transition Effect to Specific PDF Pages
//
// Shows how to load a PDF, set a fade transition on pages 4‑6 using PdfPageEditor, and save the
// modified document.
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
        const string outputPath = "transition456.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the page editor (Facades API does NOT implement IDisposable)
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Specify the pages to which the transition will be applied (1‑based indexing)
        editor.ProcessPages = new int[] { 4, 5, 6 };

        // Set transition type using the integer value that represents the desired type.
        // Fade transition corresponds to value 11 in Aspose.Pdf (adjust if using a different version).
        editor.TransitionType = 11; // Fade
        editor.TransitionDuration = 1; // 1 second

        // Apply the changes and save the output PDF
        editor.ApplyChanges();
        editor.Save(outputPath);

        Console.WriteLine($"Transition applied to pages 4‑6 and saved as '{outputPath}'.");
    }
}
