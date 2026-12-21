// Convert PDF to HTML with SVG Compression
//
// Demonstrates converting a PDF document to HTML using Aspose.Pdf while enabling compression of any
// embedded SVG graphics.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;                     // All SaveOptions are in this namespace
using Aspose.Pdf.Facades;            // Not needed here, but kept for completeness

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
            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Configure HTML save options, enabling SVG compression
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Embed all resources into the HTML (optional, but common)
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml,
                    // Compress any SVG graphics that are present
                    CompressSvgGraphicsIfAny = true,
                    // Use PNG for rasterized images inside SVG (optional)
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg
                };

                // HTML conversion requires GDI+ and is Windows‑only.
                // Wrap the save call to handle platforms where GDI+ is unavailable.
                try
                {
                    pdfDoc.Save(outputHtmlPath, htmlOpts);
                    Console.WriteLine($"HTML saved to '{outputHtmlPath}'.");
                }
                catch (TypeInitializationException)
                {
                    Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
                }
                catch (DllNotFoundException)
                {
                    Console.WriteLine("GDI+ library not found. HTML conversion is Windows‑only.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}