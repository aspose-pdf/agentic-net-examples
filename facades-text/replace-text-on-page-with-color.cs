// Replace Text on Specific PDF Page with Orange Color
//
// Shows how to bind a PDF, replace the string "2021" with "2022" on page 11, apply an orange text
// color, and save the modified document using PdfContentEditor.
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

        // PdfContentEditor does NOT implement IDisposable, so we instantiate it directly.
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Prepare a TextState that defines the replacement colour (orange).
        var orangeState = new TextState { ForegroundColor = Color.Orange };

        // Replace "2021" with "2022" on page 11 (zero‑based index 10).
        // Signature: ReplaceText(string oldValue, int pageIndex, string newValue, TextState textState)
        editor.ReplaceText("2021", 10, "2022", orangeState);

        // Save the modified PDF.
        editor.Save(outputPath);
        editor.Close();
    }
}
