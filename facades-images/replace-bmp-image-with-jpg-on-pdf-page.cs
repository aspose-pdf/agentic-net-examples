// Replace Image on PDF Page Using PdfContentEditor
//
// Shows how to bind an existing PDF, replace a BMP image on page four with a JPG at the same
// coordinates using PdfContentEditor, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";   // source PDF
        const string outputPdfPath = "output.pdf";  // result PDF
        const string newJpgPath    = "replacement.jpg"; // JPG to replace the BMP

        // Verify that all required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(newJpgPath))
        {
            Console.Error.WriteLine($"Replacement image not found: {newJpgPath}");
            return;
        }

        // PdfContentEditor does NOT implement IDisposable – do NOT wrap in using
        var editor = new PdfContentEditor();

        // Load (bind) the existing PDF document
        editor.BindPdf(inputPdfPath);

        // Replace the first image on page 4 with the new JPG.
        // Correct overload signature: ReplaceImage(int pageNumber, int imageIndex, string imagePath)
        editor.ReplaceImage(4, 1, newJpgPath);

        // Save the modified PDF to the output path
        editor.Save(outputPdfPath);

        // Optional: release resources held by the editor
        editor.Close();

        Console.WriteLine($"Image replaced and PDF saved to '{outputPdfPath}'.");
    }
}
