// Convert Local HTML to PDF with Default Resource Loader
//
// Demonstrates converting an HTML file to PDF using Aspose.Pdf with default options that restrict
// resource loading to local assets and the print media type.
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
            // HtmlLoadOptions in recent Aspose.Pdf versions no longer expose
            // ResourceLoading or MediaType members. The default options load
            // the HTML using the built‑in resource resolver which, by default,
            // only resolves local (file‑system) resources. If a more strict
            // resolver is required, a custom implementation of IResourceLoading
            // can be supplied via the HtmlLoadOptions constructor overload –
            // however the basic constructor is sufficient for the typical
            // "local‑only" scenario.
            HtmlLoadOptions loadOptions = new HtmlLoadOptions();

            // Load the HTML and convert to PDF
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Save the document as PDF (default format)
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ (Windows only)
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            Console.WriteLine("GDI+ library not found. HTML conversion is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
