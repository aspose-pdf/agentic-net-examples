// Convert HTML to PDF with Default Font Embedding
//
// Demonstrates loading an HTML file using Aspose.Pdf's HtmlLoadOptions (leaving IsEmbedFonts at its
// default) and saving it as a PDF, with platform‑specific error handling for GDI+.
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
            // Load the HTML file with default options.
            // HtmlLoadOptions.IsEmbedFonts is left unchanged to keep default font embedding behavior.
            HtmlLoadOptions loadOptions = new HtmlLoadOptions();

            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Save the document as PDF.
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // GDI+ (required for HTML conversion) is unavailable on non‑Windows platforms.
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            // GDI+ DLL not found.
            Console.WriteLine("GDI+ library not found. HTML to PDF conversion is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}