// Convert PDF to HTML with Embedded PNG Page Backgrounds
//
// Loads a PDF document and converts it to HTML while embedding each page's background as a PNG
// image using HtmlSaveOptions.RasterImagesSavingMode.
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
                // RasterImagesSavingMode set to embed PNG page backgrounds.
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsEmbeddedPartsOfPngPageBackground
                };

                // Save as HTML using the explicit options (required to get HTML output)
                pdfDoc.Save(outputHtmlPath, htmlOpts);
                Console.WriteLine($"PDF successfully converted to HTML: {outputHtmlPath}");
            }
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ which is Windows‑only.
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            // GDI+ library not present.
            Console.WriteLine("GDI+ (gdiplus.dll) not found. HTML conversion is unavailable on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}