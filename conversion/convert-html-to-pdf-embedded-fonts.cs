// Convert HTML to PDF with Embedded Fonts
//
// Demonstrates how to load an HTML file using Aspose.Pdf's HtmlLoadOptions (default IsEmbedFonts =
// true) and save it as a PDF with all fonts embedded.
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
            // HtmlLoadOptions defaults IsEmbedFonts = true, so fonts will be embedded.
            HtmlLoadOptions loadOptions = new HtmlLoadOptions();

            // Load the HTML file with the specified options.
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Saving without a SaveOptions argument writes PDF by default.
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF with embedded fonts: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ and is Windows‑only.
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            // GDI+ library missing.
            Console.WriteLine("GDI+ library not found. HTML conversion is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}