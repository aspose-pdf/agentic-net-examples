// Replace Text with Italic Formatting Using PdfContentEditor
//
// Shows how to bind a PDF, replace every occurrence of "Pending" with "Completed" on all pages,
// apply italic formatting, and save the result using Aspose.Pdf's PdfContentEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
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

        // PdfContentEditor does not implement IDisposable, instantiate directly
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Define the text state for the replacement (italic formatting)
        var italicState = new TextState
        {
            FontStyle = FontStyles.Italic
        };

        // Replace "Pending" with "Completed" on all pages (pageNumber = 0) using the TextState overload
        editor.ReplaceText("Pending", 0, "Completed", italicState);

        editor.Save(outputPath);
        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
