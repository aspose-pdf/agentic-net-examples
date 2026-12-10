// Replace Text on Specific PDF Page with Bold Italic Styling
//
// Shows how to open a PDF, replace the word "Draft" with "Final" on page 10, apply bold and italic
// formatting, and save the modified document.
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

        // Determine the actual page to work on (clamp to existing page count).
        var fileInfo = new PdfFileInfo(inputPath);
        int totalPages = fileInfo.NumberOfPages;
        fileInfo.Close();
        int targetPage = Math.Min(10, totalPages); // page numbers are 1‑based

        // Initialize the content editor.
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Define the text style for the replacement.
        var textState = new TextState
        {
            Font = FontRepository.FindFont("Arial"),
            FontSize = 12,
            FontStyle = FontStyles.Bold | FontStyles.Italic,
            ForegroundColor = Color.Black
        };

        // Replace every occurrence of "Draft" with "Final" on the target page.
        int replaceCount = 0;
        while (editor.ReplaceText("Draft", targetPage, "Final", textState))
        {
            replaceCount++;
        }

        // Save the modified PDF.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Replaced {replaceCount} occurrence(s) on page {targetPage}. PDF saved to '{outputPath}'.");
    }
}
