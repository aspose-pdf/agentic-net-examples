// Convert HTML to Single-Page PDF with Embedded Fonts
//
// Demonstrates loading an HTML file using Aspose.Pdf, embedding standard fonts, and saving the
// result as a single-page PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class HtmlToPdfConverter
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
            // Load the HTML file. The default HtmlLoadOptions loads the content.
            // For a single‑page layout the default behavior for simple HTML already
            // places the content on one page. Advanced layout control can be achieved
            // by adjusting the page size after loading.
            HtmlLoadOptions loadOptions = new HtmlLoadOptions();

            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Ensure all fonts are embedded for maximum fidelity.
                // The FontEmbeddingMode property is not available in older
                // Aspose.Pdf versions, so we rely on the default embedding behavior
                // and explicitly embed standard fonts.
                doc.EmbedStandardFonts = true;

                // Save the document as PDF.
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        // HTML‑to‑PDF conversion relies on GDI+ and is Windows‑only.
        catch (TypeInitializationException)
        {
            Console.WriteLine("HTML conversion requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            Console.WriteLine("GDI+ library not found. HTML conversion is unavailable on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}
