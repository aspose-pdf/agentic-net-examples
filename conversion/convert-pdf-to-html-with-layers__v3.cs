// Convert PDF to HTML with Layers Preserved
//
// Demonstrates how to convert a PDF document to HTML while preserving optional content groups
// (layers) as separate HTML layers using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputHtmlPath = "output.html";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Configure HTML conversion options.
                // ConvertMarkedContentToLayers preserves PDF optional content groups (layers) as separate HTML layers.
                HtmlSaveOptions htmlOptions = new HtmlSaveOptions
                {
                    ConvertMarkedContentToLayers = true,
                    // Optional: embed all resources into a single HTML file.
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml,
                    // Optional: rasterize images as PNGs embedded in SVG (works on Windows).
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg
                };

                // Save as HTML using the explicit options (required to get HTML output).
                pdfDoc.Save(outputHtmlPath, htmlOptions);
                Console.WriteLine($"PDF successfully converted to HTML with layers: {outputHtmlPath}");
            }
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ and is Windows‑only.
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipping on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}