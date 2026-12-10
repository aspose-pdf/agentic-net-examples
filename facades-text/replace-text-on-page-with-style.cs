// Replace Text on a Specific PDF Page with Styling
//
// Demonstrates loading a PDF with PdfContentEditor, replacing the word "Draft" with "Final" on page
// 13, applying bold green formatting, and saving the result.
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

        try
        {
            // PdfContentEditor implements IDisposable – wrap in using for deterministic cleanup
            using (PdfContentEditor editor = new PdfContentEditor())
            {
                // Load the source PDF
                editor.BindPdf(inputPath);

                // Define the visual style for the replacement text
                TextState replaceStyle = new TextState
                {
                    FontStyle       = FontStyles.Bold,
                    ForegroundColor = Aspose.Pdf.Color.Green
                };

                // Replace "Draft" with "Final" on page 13.
                // PdfContentEditor uses zero‑based page indexing; page 13 => index 12.
                editor.ReplaceText("Draft", 12, "Final", replaceStyle);

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}