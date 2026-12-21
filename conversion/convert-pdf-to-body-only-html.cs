// Convert PDF to HTML Body Markup with PNG Background Images
//
// Demonstrates how to convert a PDF file to HTML using Aspose.Pdf, generating only the flow body
// markup and embedding raster images as PNG backgrounds within SVG.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // HtmlSaveOptions resides here

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputHtml = "output.html";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Configure HTML conversion:
                // - FixedLayout = false => generate only body markup (flow HTML)
                // - RasterImagesSavingMode = AsPngImagesEmbeddedIntoSvg => raster images become PNG backgrounds
                // - PartsEmbeddingMode = EmbedAllIntoHtml => embed resources directly into the HTML file
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    FixedLayout = false,
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
                };

                // HTML conversion uses GDI+ and is Windows‑only; handle platform limitations gracefully
                try
                {
                    pdfDoc.Save(outputHtml, htmlOpts);
                    Console.WriteLine($"HTML saved to '{outputHtml}'.");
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
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}