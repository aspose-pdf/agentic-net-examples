// Move Page Origin and Set Zoom with PdfPageEditor
//
// Demonstrates loading a PDF, selecting a specific page, moving its origin to new coordinates,
// setting a zoom factor, and saving the result using Aspose.Pdf.Facades.PdfPageEditor.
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

        try
        {
            // Use PdfPageEditor inside a using block to ensure proper disposal
            using (PdfPageEditor editor = new PdfPageEditor())
            {
                // Load the source PDF
                editor.BindPdf(inputPath);

                // Specify the page(s) to edit – 1‑based indexing
                editor.ProcessPages = new[] { 15 };

                // Move the origin of the selected page to (10, 30)
                editor.MovePosition(10f, 30f);

                // Set the zoom factor for the selected page(s)
                editor.Zoom = 1.0f;

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
