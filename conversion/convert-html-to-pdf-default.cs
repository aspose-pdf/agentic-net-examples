// HTML to PDF Conversion with Default Options
//
// Demonstrates loading an HTML file using the default HtmlLoadOptions and saving it as a PDF
// document with Aspose.Pdf. Includes basic error handling for missing files and platform
// limitations.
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
        const string pdfPath  = "DefaultConversion.pdf";

        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        try
        {
            // Load the HTML file with default HtmlLoadOptions
            using (Document doc = new Document(htmlPath, new HtmlLoadOptions()))
            {
                // Save the document as PDF
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        catch (TypeInitializationException)
        {
            // GDI+ is required for HTML conversion; handle non‑Windows platforms gracefully
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion error: {ex.Message}");
        }
    }
}