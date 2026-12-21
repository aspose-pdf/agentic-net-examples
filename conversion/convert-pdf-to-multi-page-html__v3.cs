// Convert PDF to Multi-Page HTML with Embedded Resources
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring HtmlSaveOptions to split each page into
// separate HTML files, embed images and resources, and save the result, including basic error
// handling.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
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
                // Configure HTML conversion options
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Split each PDF page into a separate HTML file
                    SplitIntoPages = true,

                    // NOTE: CompressSvgGraphics property is not available in the referenced Aspose.Pdf version
                    // and has been removed. SVG graphics will be generated using the default handling.

                    // Embed raster images as PNG inside SVG (recommended for Windows GDI+ conversion)
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,

                    // Embed all resources (fonts, CSS, etc.) into the HTML files
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
                };

                // Perform the conversion; on non‑Windows platforms this may throw TypeInitializationException
                try
                {
                    pdfDoc.Save(outputHtmlPath, htmlOpts);
                    Console.WriteLine($"HTML conversion completed: {outputHtmlPath}");
                }
                catch (TypeInitializationException)
                {
                    Console.WriteLine("HTML conversion requires GDI+ and is only supported on Windows. Skipping conversion.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
