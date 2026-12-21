// Convert PDF to HTML with Layers Preservation
//
// Demonstrates converting a PDF document to HTML while preserving optional content groups (layers)
// as separate HTML layers using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputHtml = "output.html";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Configure HTML conversion options
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Preserve PDF optional content groups (layers) as separate HTML layers
                    ConvertMarkedContentToLayers = true,

                    // Embed images directly into the HTML (optional, but common)
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,

                    // Optional: embed all resources into a single HTML file
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
                };

                // Perform the conversion. On non‑Windows platforms this may throw
                // TypeInitializationException or DllNotFoundException because GDI+ is required.
                pdfDoc.Save(outputHtml, htmlOpts);
                Console.WriteLine($"PDF successfully converted to HTML with layers: {outputHtml}");
            }
        }
        catch (TypeInitializationException)
        {
            Console.WriteLine("HTML conversion requires GDI+ and is only supported on Windows. Skipping conversion.");
        }
        catch (DllNotFoundException)
        {
            Console.WriteLine("GDI+ library not found. HTML conversion is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}