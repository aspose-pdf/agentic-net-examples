// Replace Text on Specific PDF Page with Formatting
//
// Demonstrates how to open a PDF with PdfContentEditor, replace a word on a given page, and apply
// bold styling with a larger font size before saving the document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with PdfContentEditor
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Define the text appearance: bold and larger font
        TextState textState = new TextState();
        textState.Font      = FontRepository.FindFont("Arial"); // choose an available font
        textState.FontSize  = 14;                               // increase font size
        textState.FontStyle = FontStyles.Bold;                  // apply bold style

        // Replace the word "Sample" with "Demo" on page 12 (pages are 1‑based)
        editor.ReplaceText("Sample", 12, "Demo", textState);

        // Save the modified document
        editor.Save(outputPath);
    }
}