// Convert PDF to HTML with Body-Only Markup and Embedded Resources
//
// Demonstrates converting a PDF file to a single HTML document using Aspose.Pdf, generating only
// the <body> markup and embedding all CSS, fonts, and other resources directly into the HTML.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string htmlPath = "output.html";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document
            Document doc = new Document(pdfPath);

            // Configure HTML conversion options
            HtmlSaveOptions htmlOpts = new HtmlSaveOptions
            {
                // Produce only the <body> markup (no <html>, <head>, etc.)
                HtmlMarkupGenerationMode = HtmlSaveOptions.HtmlMarkupGenerationModes.WriteOnlyBodyContent,
                // Keep the output in a single HTML file
                SplitIntoPages = false,
                // Embed CSS, fonts and other resources directly into the HTML
                PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
                // The property "CompressSvgGraphics" does not exist in the referenced Aspose.Pdf version;
                // default SVG handling is used.
            };

            // Save the PDF as HTML using the configured options
            doc.Save(htmlPath, htmlOpts);
            Console.WriteLine($"HTML saved to '{htmlPath}'.");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion uses GDI+ and is only supported on Windows
            Console.WriteLine("HTML conversion requires Windows (GDI+). Operation skipped.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
