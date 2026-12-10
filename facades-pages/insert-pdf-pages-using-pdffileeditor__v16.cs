// Insert PDF Pages Using PdfFileEditor
//
// Shows how to insert pages 1‑2 from a source PDF into a target PDF at a specific position using
// Aspose.Pdf.Facades.PdfFileEditor and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "final.pdf";

        // Verify that the input files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable, so instantiate directly
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 1‑2 from source.pdf into target.pdf at page 7 and save as final.pdf
            editor.Insert(targetPath, 7, sourcePath, 1, 2, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}