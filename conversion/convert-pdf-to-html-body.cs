// Convert PDF to HTML Body Markup
//
// Demonstrates how to load a PDF with Aspose.Pdf and save it as a single HTML file that contains
// only the <body> markup, embedding all resources for a lightweight output.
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
        const string outputHtml = "output_body.html";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Configure HTML conversion options.
            // HtmlMarkupGenerationMode.WriteOnlyBodyContent generates only the <body> markup (no <html>/<head> wrapper).
            // PartsEmbeddingMode = EmbedAllIntoHtml embeds all resources (CSS, JS) into the single file.
            // RasterImagesSavingMode = AsPngImagesEmbeddedIntoSvg stores images as PNGs inside SVG for lightweight output.
            HtmlSaveOptions htmlOpts = new HtmlSaveOptions
            {
                HtmlMarkupGenerationMode = HtmlSaveOptions.HtmlMarkupGenerationModes.WriteOnlyBodyContent,
                PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml,
                RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,
                SplitIntoPages = false // single HTML file
            };

            // HTML conversion relies on GDI+ and is Windows‑only.
            // Wrap the save call to avoid crashes on macOS/Linux.
            try
            {
                pdfDoc.Save(outputHtml, htmlOpts);
                Console.WriteLine($"HTML body saved to '{outputHtml}'.");
            }
            catch (TypeInitializationException)
            {
                Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
            }
            catch (DllNotFoundException)
            {
                Console.WriteLine("GDI+ library not found. HTML conversion is unavailable on this platform.");
            }
        }
    }
}
