// Shift Page Origin Using PdfPageEditor
//
// Demonstrates opening a PDF with PdfPageEditor, moving the origin of page 1 by (10,10) points
// using MovePosition, and saving the modified document.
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
        const string outputPath = "shifted.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does not implement IDisposable, so a plain instance is sufficient
        var editor = new PdfPageEditor();

        // Load the PDF document into the editor
        editor.BindPdf(inputPath);

        // Choose the page(s) to affect – 1‑based indexing
        editor.ProcessPages = new[] { 1 };

        // Shift the origin of the selected page(s) by (10, 10) points
        editor.MovePosition(10f, 10f);

        // Save the modified PDF to a new file
        editor.Save(outputPath);

        // Release any resources held by the editor
        editor.Close();

        Console.WriteLine($"Page origin shifted and saved to '{outputPath}'.");
    }
}
