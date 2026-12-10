// Split PDF After Page 50 Using PdfFileEditor
//
// Shows how to split a PDF into two documents—pages 1‑50 and pages 51‑end—by using
// Aspose.Pdf.Facades.PdfFileEditor.SplitFromFirst and SplitToEnd.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath   = "input.pdf";          // source PDF
        const string firstPart   = "first_50.pdf";       // pages 1‑50
        const string secondPart  = "remaining.pdf";      // pages 51‑end

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Split from the first page up to page 50 (inclusive)
            // Correct signature: SplitFromFirst(string sourceFile, int endPage, string outputFile)
            editor.SplitFromFirst(inputPath, 50, firstPart);

            // Split from page 51 to the end of the document
            // Correct signature: SplitToEnd(string sourceFile, int startPage, string outputFile)
            editor.SplitToEnd(inputPath, 51, secondPart);

            Console.WriteLine($"Created '{firstPart}' and '{secondPart}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
