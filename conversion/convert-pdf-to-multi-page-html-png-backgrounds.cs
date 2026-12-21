// Convert PDF to Multi-Page HTML with PNG Backgrounds
//
// Loads a PDF, configures HtmlSaveOptions to embed each page as a PNG image inside an SVG
// background, and saves the result as separate HTML files for each page.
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
            using (Document doc = new Document(inputPdf))
            {
                // HtmlSaveOptions must be supplied; otherwise a PDF is written regardless of extension.
                Aspose.Pdf.HtmlSaveOptions htmlOpts = new Aspose.Pdf.HtmlSaveOptions
                {
                    // Split each PDF page into a separate HTML file.
                    SplitIntoPages = true,
                    // Embed raster images as PNGs in SVG backgrounds (page backgrounds).
                    RasterImagesSavingMode = Aspose.Pdf.HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg
                };

                // HTML conversion uses GDI+ and is Windows‑only.
                try
                {
                    doc.Save(outputHtml, htmlOpts);
                    Console.WriteLine($"HTML saved to '{outputHtml}' with pages split.");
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