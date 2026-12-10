// Replace Text on Specific PDF Page with Italic Styling
//
// Shows how to bind a PDF, replace all occurrences of "Confidential" with "Public" on a given page,
// apply italic formatting, count the replacements, and save the modified document.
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
        const string oldText    = "Confidential";
        const string newText    = "Public";
        const int    requestedPage = 15;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine the actual page to work on (clamp to existing page count)
        int actualPage = requestedPage;
        try
        {
            var fileInfo = new PdfFileInfo(inputPath);
            int totalPages = fileInfo.NumberOfPages;
            fileInfo.Close();
            actualPage = Math.Min(requestedPage, totalPages);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unable to read PDF page count: {ex.Message}");
            return;
        }

        // Bind the PDF with PdfContentEditor (does not implement IDisposable)
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Prepare the text state for the replacement (italic style)
        var textState = new TextState
        {
            Font = FontRepository.FindFont("Arial"), // fallback to a common font
            FontSize = 12,
            FontStyle = FontStyles.Italic,
            // Optional: set a color if desired
            // ForegroundColor = Color.Black
        };

        // Perform replacement on the selected page and count how many times it occurs
        int replaceCount = 0;
        while (editor.ReplaceText(oldText, actualPage, newText, textState))
        {
            replaceCount++;
        }

        // Save the modified PDF
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Replacements on page {actualPage}: {replaceCount}");
    }
}
