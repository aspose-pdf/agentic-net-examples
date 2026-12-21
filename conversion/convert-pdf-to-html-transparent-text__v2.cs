// Convert PDF to HTML with Transparent Text Preservation
//
// Shows how to convert a PDF to HTML using Aspose.Pdf while preserving transparent and shadowed
// text by enabling SaveTransparentTexts and SaveShadowedTextsAsTransparentTexts.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Configure HTML conversion options
            HtmlSaveOptions htmlOpts = new HtmlSaveOptions
            {
                // Preserve transparent text and treat shadowed text as transparent
                SaveTransparentTexts = true,
                SaveShadowedTextsAsTransparentTexts = true,

                // Optional: embed images as PNGs inside SVG (common for full fidelity)
                RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg
            };

            // HTML conversion requires GDI+ (Windows only). Wrap in try‑catch for cross‑platform safety.
            try
            {
                pdfDoc.Save(outputHtml, htmlOpts);
                Console.WriteLine($"HTML saved to '{outputHtml}'.");
            }
            catch (TypeInitializationException)
            {
                Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error during HTML conversion: {ex.Message}");
            }
        }
    }
}