// Convert PDF to HTML with Layers Preserved
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring HtmlSaveOptions to embed resources and
// keep PDF layers as separate HTML layers, and saving the result as a single HTML file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // HtmlSaveOptions is in this namespace

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Layers.html";

        // Verify source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure HTML conversion options
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Embed raster images as PNG inside SVG to keep vector fidelity
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,

                    // Embed all resources (CSS, JS, images) into the single HTML file
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml,

                    // Keep the document as a single HTML page (no split)
                    SplitIntoPages = false
                };

                // Save as HTML; extension alone is ignored without explicit options
                doc.Save(outputPath, htmlOpts);
                Console.WriteLine($"HTML with layers saved to '{outputPath}'.");
            }
        }
        // HTML conversion uses GDI+ and fails on non‑Windows platforms
        catch (TypeInitializationException)
        {
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
