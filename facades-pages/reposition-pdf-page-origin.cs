// Reposition PDF Page Origin Using PdfPageEditor
//
// Demonstrates how to open a PDF, shift the origin of page 3 to coordinates (15, 25) with
// PdfPageEditor.MovePosition, and save the modified document.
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
        const string outputPath = "repositioned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfPageEditor implements IDisposable, so wrap it in a using block
            using (PdfPageEditor editor = new PdfPageEditor())
            {
                // Load the source PDF
                editor.BindPdf(inputPath);

                // Choose the page(s) to affect – page numbers are 1‑based
                editor.ProcessPages = new[] { 3 };

                // Move the origin of the selected page to (15, 25)
                // MovePosition takes only the X and Y offsets (float)
                editor.MovePosition(15f, 25f);

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"Repositioned PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
