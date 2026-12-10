// Replace Text in PDF using PdfContentEditor
//
// Demonstrates loading a PDF with PdfContentEditor, replacing multiple text strings on all pages,
// and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // needed for TextState (can be null)

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "textReplaced.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor implements IDisposable; use using for deterministic disposal
        using (PdfContentEditor editor = new PdfContentEditor())
        {
            // Bind the source PDF document
            editor.BindPdf(inputPath);

            // Replace desired text strings.
            // Correct overload: ReplaceText(string oldValue, int pageNumber, string newValue, TextState textState)
            // pageNumber = 0 means all pages. Passing null for TextState keeps original formatting.
            editor.ReplaceText("OldString1", 0, "NewString1", null);
            editor.ReplaceText("OldString2", 0, "NewString2", null);
            editor.ReplaceText("Sample", 0, "Example", null);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Text replacement completed. Saved to '{outputPath}'.");
    }
}
