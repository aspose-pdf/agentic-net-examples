// Replace Text with Green Color Using PdfContentEditor
//
// Demonstrates loading a PDF, replacing all occurrences of "Alpha" with "Beta", applying a green
// text color to the replacement, and saving the modified document using Aspose.Pdf's
// PdfContentEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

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

        // PdfContentEditor does NOT implement IDisposable, so no using block
        PdfContentEditor editor = new PdfContentEditor();

        // Load the PDF document
        editor.BindPdf(inputPath);

        // Define the text state for the replacement (green color)
        TextState replacementState = new TextState
        {
            // Use Aspose.Pdf.Color for cross‑platform compatibility
            ForegroundColor = Aspose.Pdf.Color.Green
        };

        // Replace all occurrences of "Alpha" with "Beta" using the TextState overload
        editor.ReplaceText("Alpha", "Beta", replacementState);

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"Replaced text saved to '{outputPath}'.");
    }
}
