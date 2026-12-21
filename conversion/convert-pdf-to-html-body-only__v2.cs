// Convert PDF to HTML Body-Only Content
//
// Shows how to load a PDF with Aspose.Pdf, configure HtmlSaveOptions to generate only the body
// markup, embed all resources, and save the result as a single HTML file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputHtml = "BodyOnly.html";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Configure HTML conversion to output only the body content
                var htmlOpts = new HtmlSaveOptions
                {
                    // WriteOnlyBodyContent generates HTML without <html>, <head>, <body> tags
                    HtmlMarkupGenerationMode = HtmlSaveOptions.HtmlMarkupGenerationModes.WriteOnlyBodyContent,
                    // Embed raster images directly into SVG to keep a single HTML file
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,
                    // Embed all resources (fonts, CSS, etc.) into the HTML
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml,
                    // Produce a single HTML file rather than separate pages
                    SplitIntoPages = false
                };

                // Save as HTML with the specified options
                pdfDoc.Save(outputHtml, htmlOpts);
                Console.WriteLine($"HTML body saved to '{outputHtml}'.");
            }
        }
        catch (TypeInitializationException)
        {
            // HTML conversion requires GDI+ (Windows only)
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
