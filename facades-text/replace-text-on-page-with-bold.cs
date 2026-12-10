// Replace Text on Specific PDF Page with Bold Styling
//
// Shows how to load a PDF using PdfContentEditor, replace the word "Summary" with "Overview" on
// page 2, apply a bold Arial font, and save the modified document.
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

        // Load the PDF into PdfContentEditor
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Define the text style (bold)
        Aspose.Pdf.Text.TextState textState = new Aspose.Pdf.Text.TextState();
        textState.Font      = Aspose.Pdf.Text.FontRepository.FindFont("Arial");
        textState.FontStyle = Aspose.Pdf.Text.FontStyles.Bold;

        // Replace "Summary" with "Overview" on page 2
        // Page numbers are 1‑based for PdfContentEditor
        editor.ReplaceText("Summary", 2, "Overview", textState);

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}