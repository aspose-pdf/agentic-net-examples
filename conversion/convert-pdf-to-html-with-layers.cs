// Convert PDF to HTML with Layer Separation
//
// Demonstrates loading a PDF, configuring HtmlSaveOptions to convert marked content into separate
// HTML layers, and saving the result as an HTML file while handling missing files and
// platform‑specific limitations.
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

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Configure HTML conversion options
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Separate PDF optional content groups (layers) into distinct HTML layers
                    ConvertMarkedContentToLayers = true,

                    // Optional: embed images as PNGs inside SVG (cross‑platform safe)
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg
                };

                // Save as HTML; passing HtmlSaveOptions ensures non‑PDF output
                doc.Save(outputHtml, htmlOpts);
                Console.WriteLine($"HTML with layers saved to '{outputHtml}'.");
            }
        }
        // HTML conversion uses GDI+ and is Windows‑only; handle gracefully on other OSes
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