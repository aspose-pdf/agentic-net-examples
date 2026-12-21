// Convert HTML to PDF with No Font Embedding and Single-Page Rendering
//
// Demonstrates how to convert an HTML file to a PDF using Aspose.Pdf while disabling font embedding
// and rendering the entire HTML content on a single PDF page.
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

        // Verify the HTML source exists
        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        try
        {
            // Configure HTML loading options
            HtmlLoadOptions loadOptions = new HtmlLoadOptions
            {
                IsEmbedFonts       = false, // Do not embed fonts in the PDF
                IsRenderToSinglePage = true // Render the whole HTML on a single PDF page
            };

            // Load the HTML and convert to PDF inside a using block for deterministic disposal
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                doc.Save(pdfPath); // Save as PDF (no SaveOptions needed for PDF output)
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        // HTML-to-PDF conversion requires GDI+ (Windows only)
        catch (TypeInitializationException)
        {
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}