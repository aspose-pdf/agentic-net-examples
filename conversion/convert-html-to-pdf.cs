// Convert HTML to PDF with Print‑Optimized Layout
//
// Demonstrates how to convert an HTML file to PDF using Aspose.Pdf while setting
// HtmlLoadOptions.HtmlMediaType to Print for a print‑optimized layout.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Input HTML file and output PDF file paths
        const string htmlPath = "input.html";
        const string pdfPath  = "output.pdf";

        // Verify the HTML file exists
        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        try
        {
            // Configure HTML loading options for print‑optimized layout
            HtmlLoadOptions loadOptions = new HtmlLoadOptions();
            // The HtmlMediaType enum lives in the Aspose.Pdf namespace, not as a nested member of HtmlLoadOptions
            loadOptions.HtmlMediaType = Aspose.Pdf.HtmlMediaType.Print;

            // Load the HTML document using the configured options
            using (Document doc = new Document(htmlPath, loadOptions))
            {
                // Save the document as PDF
                doc.Save(pdfPath);
            }

            Console.WriteLine($"HTML successfully converted to PDF: '{pdfPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}
