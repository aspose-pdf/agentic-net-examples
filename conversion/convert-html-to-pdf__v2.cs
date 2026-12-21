// Convert HTML to PDF with Aspose.Pdf
//
// Loads an HTML file using Aspose.Pdf's HtmlLoadOptions, creates a Document, and saves it as a PDF
// file named Sample.pdf.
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
        const string pdfPath  = "Sample.pdf";

        // Verify the HTML source exists
        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        try
        {
            // Load the HTML file. HtmlLoadOptions is in Aspose.Pdf namespace.
            HtmlLoadOptions loadOptions = new HtmlLoadOptions();

            // Wrap Document in a using block for deterministic disposal.
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Save as PDF. No SaveOptions needed because PDF is the default format.
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: {pdfPath}");
        }
        // HTML‑to‑PDF conversion requires GDI+ (Windows only). Handle the platform limitation.
        catch (TypeInitializationException)
        {
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}