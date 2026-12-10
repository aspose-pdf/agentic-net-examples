// Apply Page Transition to Specific PDF Pages
//
// Demonstrates loading a PDF, applying a fade transition to pages 2 and 3 using PdfPageEditor, and
// saving the modified document.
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
        const string outputPath = "transition23.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Pages are 1‑based. Apply transition to pages 2 and 3.
        int[] pagesToEdit = new int[] { 2, 3 };

        // Use PdfPageEditor to set page transitions (the older PageTransition class is not available).
        using (PdfPageEditor editor = new PdfPageEditor(doc))
        {
            editor.ProcessPages = pagesToEdit;
            // Transition type values (as of Aspose.PDF 26.x):
            // 0 – None, 1 – Replace, 2 – Fade, 3 – Fly, 4 – Cover, etc.
            editor.TransitionType = 2; // Fade transition
            editor.TransitionDuration = 1; // 1 second
            editor.ApplyChanges();
            editor.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with transitions to '{outputPath}'.");
    }
}
