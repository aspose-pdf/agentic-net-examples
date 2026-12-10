// Replace Text on Specific PDF Page Using PdfContentEditor
//
// Demonstrates loading a PDF with PdfContentEditor, replacing the phrase "Version 1" with "Version
// 2" on page 7, counting the replacement, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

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

        // PdfContentEditor does NOT implement IDisposable, so no using block is required.
        var editor = new PdfContentEditor();

        // Load the PDF document.
        editor.BindPdf(inputPath);

        // Replace "Version 1" with "Version 2" on page 7.
        // ReplaceText returns a bool indicating whether any replacement was made.
        bool replaced = editor.ReplaceText("Version 1", "Version 2", 7);
        int replacementCount = replaced ? 1 : 0; // count is 1 if a replacement occurred, otherwise 0

        Console.WriteLine($"Replacements on page 7: {replacementCount}");

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
