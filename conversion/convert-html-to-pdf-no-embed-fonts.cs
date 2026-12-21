// Convert HTML to PDF without Embedding Fonts
//
// Demonstrates loading an HTML file with Aspose.Pdf using HtmlLoadOptions to disable font embedding
// and saving the result as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string htmlPath = "input.html";
        const string pdfPath  = "output.pdf";

        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        try
        {
            // Load HTML with fonts not embedded
            HtmlLoadOptions loadOptions = new HtmlLoadOptions
            {
                IsEmbedFonts = false
            };

            // Wrap Document in using for deterministic disposal
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Save as PDF (no SaveOptions needed for PDF output)
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion uses GDI+ and is Windows‑only
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}