// Set Ledger Page Size and Transition Duration on Specific PDF Pages
//
// The example loads a PDF, changes pages 58‑60 to Ledger (11" x 17") size, applies a 4‑second page
// transition using PdfPageEditor, and saves the modified document.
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

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Pages we want to modify (1‑based indexing).
        int[] targetPages = { 58, 59, 60 };

        // ---------------------------------------------------------------------
        // 1️⃣ Set page size to Ledger (11" x 17" = 792pt x 1224pt).
        // ---------------------------------------------------------------------
        foreach (int pageNumber in targetPages)
        {
            if (pageNumber > doc.Pages.Count) continue; // skip if the document is shorter.

            Page page = doc.Pages[pageNumber];
            // Ledger size in points (1 inch = 72 points).
            page.PageInfo.Width = 1224;  // 17 inches * 72
            page.PageInfo.Height = 792;  // 11 inches * 72
        }

        // ---------------------------------------------------------------------
        // 2️⃣ Apply a transition duration of 4 seconds using PdfPageEditor.
        // ---------------------------------------------------------------------
        using (PdfPageEditor editor = new PdfPageEditor(doc))
        {
            editor.ProcessPages = targetPages;          // pages to affect
            editor.TransitionDuration = 4;              // duration in seconds
            // TransitionType is optional – if you need a specific style, set it using the integer value.
            // Example: editor.TransitionType = 4; // Cover transition
            editor.ApplyChanges();
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
