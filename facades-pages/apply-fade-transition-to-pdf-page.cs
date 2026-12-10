// Apply Fade Transition to PDF Page Using PdfPageEditor
//
// Demonstrates loading a PDF, setting a fade transition on the first page with PdfPageEditor, and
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
        const string outputPath = "transition1.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Apply a Fade transition (1 second) to the first page using PdfPageEditor
        using (PdfPageEditor editor = new PdfPageEditor(doc))
        {
            // Process only page 1 (1‑based index)
            editor.ProcessPages = new int[] { 1 };

            // TransitionType is an integer property; use the value that represents Fade (11).
            editor.TransitionType = 11; // Fade transition
            editor.TransitionDuration = 1; // duration in seconds

            // Apply the changes and save the result
            editor.ApplyChanges();
            editor.Save(outputPath);
        }

        Console.WriteLine($"Transition applied and saved to '{outputPath}'.");
    }
}
