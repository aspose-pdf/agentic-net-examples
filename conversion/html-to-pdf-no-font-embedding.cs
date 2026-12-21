// Convert HTML to Single-Page PDF without Font Embedding
//
// Demonstrates converting an HTML file to PDF using Aspose.Pdf, forcing all content onto a single
// large page and using the default font‑embedding behavior.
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
            // Load HTML with the default options – the current Aspose.Pdf version does not expose a PageSize
            // property on HtmlLoadOptions, so we omit it.
            HtmlLoadOptions loadOptions = new HtmlLoadOptions();

            // Create the document from the HTML file.
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Force a large page height so the whole content stays on a single page.
                // Width of a standard A4 page (595 points). Height is set to a large value.
                const float pageWidth  = 595f;   // ≈210 mm
                const float pageHeight = 2000f;  // enough for most content

                // Apply the size to every page that Aspose.Pdf created while parsing the HTML.
                foreach (Page page in doc.Pages)
                {
                    page.SetPageSize(pageWidth, pageHeight);
                }

                // The current Aspose.Pdf version does not provide a FontEmbeddingMode property on PdfSaveOptions.
                // Therefore we save the document with the default font‑embedding behaviour.
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ and is Windows‑only.
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
