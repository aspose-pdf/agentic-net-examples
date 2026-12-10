// Replace Text on Page 3 with Red Color using PdfContentEditor
//
// The example opens a PDF, replaces the word "Draft" with "Release" on page three, and applies a
// red text color using Aspose.Pdf's PdfContentEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // For TextState, TextReplaceOptions, FontRepository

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

        try
        {
            // PdfContentEditor does NOT implement IDisposable, so no using block
            PdfContentEditor editor = new PdfContentEditor();

            // Load the PDF document
            editor.BindPdf(inputPath);

            // Prepare the text state that defines the replacement appearance (red colour)
            TextState replaceState = new TextState
            {
                // Choose a font that exists in the PDF or the system; Arial is a safe default
                Font = FontRepository.FindFont("Arial"),
                FontSize = 12,
                ForegroundColor = Color.Red
            };

            // Replace "Draft" with "Release" on page 3 using the overload that expects
            // (oldText, pageNumber, newText, TextState)
            editor.ReplaceText("Draft", 3, "Release", replaceState);

            // Save the modified PDF
            editor.Save(outputPath);

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
