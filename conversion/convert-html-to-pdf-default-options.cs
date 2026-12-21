// Convert HTML to PDF with Aspose.Pdf
//
// Demonstrates loading an HTML file using default HtmlLoadOptions and saving it as a PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string htmlPath = "Input.html";
        const string pdfPath  = "Output.pdf";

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
            // HTML-to-PDF conversion requires GDI+ (Windows only)
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            // GDI+ library missing
            Console.WriteLine("GDI+ library not found. HTML conversion is Windows-only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}