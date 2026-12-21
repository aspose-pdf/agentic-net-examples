// Convert HTML to Single-Page PDF
//
// Shows how to load an HTML file with HtmlLoadOptions set to render all content on a single PDF
// page and save it as a PDF using Aspose.Pdf.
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
            // Load HTML with rendering to a single PDF page
            HtmlLoadOptions loadOptions = new HtmlLoadOptions
            {
                IsRenderToSinglePage = true
            };

            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Save as PDF (no SaveOptions needed for PDF output)
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to single-page PDF: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion uses GDI+ and is Windows‑only
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            // GDI+ library missing
            Console.WriteLine("GDI+ library not found. HTML conversion is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion error: {ex.Message}");
        }
    }
}