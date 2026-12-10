// Replace Text in PDF Using PdfContentEditor
//
// Demonstrates loading a PDF with PdfContentEditor, replacing all occurrences of the word
// "Confidential" with "Public", and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfContentEditor does NOT implement IDisposable, so no using block
            PdfContentEditor editor = new PdfContentEditor();

            // Load the PDF document
            editor.BindPdf(inputPath);

            // Replace every occurrence of "Confidential" with "Public"
            editor.ReplaceText("Confidential", "Public");

            // Save the modified PDF
            editor.Save(outputPath);

            Console.WriteLine($"Text replacement completed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}