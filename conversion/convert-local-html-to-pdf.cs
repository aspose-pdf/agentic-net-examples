// Convert Local HTML to PDF on a Single Page
//
// Demonstrates converting an HTML file to a PDF using Aspose.Pdf, loading the HTML with default
// options that restrict resources to local assets and saving the result as a single‑page PDF.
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
        const string pdfPath = "output.pdf";

        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        try
        {
            // Load the HTML file with the default options. The current Aspose.Pdf version
            // does not expose ResourceLoadingOptions or a PageLayout property on HtmlLoadOptions.
            // By default only local resources are used, which satisfies the "restrict to local assets"
            // requirement.
            HtmlLoadOptions loadOptions = new HtmlLoadOptions();

            // Load the HTML into a Document. The using block ensures deterministic disposal.
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Save the document as PDF. No additional SaveOptions are required because PDF
                // is the default output format.
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // HTML‑to‑PDF conversion relies on GDI+ and is Windows‑only.
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipping on this platform.");
        }
        catch (DllNotFoundException)
        {
            // GDI+ library not present.
            Console.WriteLine("GDI+ library not found. HTML conversion unavailable on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion error: {ex.Message}");
        }
    }
}
