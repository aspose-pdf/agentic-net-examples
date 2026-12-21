// Convert HTML to PDF Using Print Media Type
//
// Demonstrates loading an HTML file with the Print media type via HtmlLoadOptions and saving it as
// a PDF using Aspose.Pdf.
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

        // Configure HTML loading to use the Print media type.
        HtmlLoadOptions loadOptions = new HtmlLoadOptions
        {
            HtmlMediaType = HtmlMediaType.Print
        };

        try
        {
            // Load the HTML document with the specified options.
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Saving without a SaveOptions argument always produces PDF.
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: '{pdfPath}'.");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion requires GDI+ (Windows only).
            Console.WriteLine("HTML-to-PDF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}