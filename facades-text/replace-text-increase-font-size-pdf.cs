// Replace Text and Increase Font Size in PDF
//
// Shows how to open a PDF with PdfContentEditor, replace every occurrence of a string, adjust the
// font size, and save the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create the editor and bind the source PDF
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Define the new text appearance (increase font size)
        TextState textState = new TextState
        {
            FontSize = 14 // increase font size as needed
        };

        // Replace all occurrences of "2022" with "2023" on all pages (pageNumber = 0)
        editor.ReplaceText("2022", 0, "2023", textState);

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}