// Replace Text with Italic Formatting Using PdfContentEditor
//
// Shows how to bind a PDF, replace all occurrences of "2020" with "2021", and apply italic style to
// the replacement text using Aspose.Pdf's PdfContentEditor.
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

        // Define the text state for the replacement text (italic style)
        TextState italicState = new TextState();
        italicState.FontStyle = FontStyles.Italic;

        // Bind the PDF, replace text, and save the result
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Replace all occurrences of "2020" with "2021" on all pages (pageNumber = 0)
        editor.ReplaceText("2020", 0, "2021", italicState);

        editor.Save(outputPath);
        Console.WriteLine($"Replaced text saved to '{outputPath}'.");
    }
}