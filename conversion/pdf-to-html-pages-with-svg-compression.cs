// Convert PDF to HTML with Page Splitting and SVG Compression
//
// Shows how to use Aspose.Pdf to convert a PDF into HTML, create a separate HTML file for each PDF
// page, and embed raster images as PNG inside SVG for compactness.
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
        const string htmlOutput = "output.html";

        // Verify input file exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Configure HTML conversion options
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Create a separate HTML file for each PDF page
                    SplitIntoPages = true,

                    // Embed raster images as PNG inside SVG to keep them compact
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,

                    // Optional: embed all resources (CSS, JS) into the HTML files
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
                };

                // HTML conversion (requires GDI+ on Windows)
                try
                {
                    doc.Save(htmlOutput, htmlOpts);
                    Console.WriteLine($"PDF successfully converted to HTML with pages split: {htmlOutput}");
                }
                catch (TypeInitializationException)
                {
                    // GDI+ not available on non‑Windows platforms
                    Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}