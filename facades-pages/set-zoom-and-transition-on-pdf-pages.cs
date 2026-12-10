// Set Zoom and Transition on Specific PDF Pages
//
// Shows how to use Aspose.Pdf.Facades.PdfPageEditor to apply a zoom factor and a page transition to
// pages 49‑51 of a PDF and then save the result.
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

        // Load the document first.
        Document doc = new Document(inputPath);

        // PdfPageEditor implements IDisposable; use a using block.
        using (PdfPageEditor editor = new PdfPageEditor(doc))
        {
            // Pages are 1‑based.
            editor.ProcessPages = new int[] { 49, 50, 51 };

            // Set zoom factor.
            editor.Zoom = 1.4f;

            // Transition type is set via the integer property.
            // 3 corresponds to the required transition style.
            editor.TransitionType = 3;
            // Optional: set duration (seconds) if desired.
            editor.TransitionDuration = 1;

            // Apply the changes before saving.
            editor.ApplyChanges();
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with zoom and transition to '{outputPath}'.");
    }
}
