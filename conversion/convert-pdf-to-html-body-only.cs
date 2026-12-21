// Convert PDF to HTML Body‑Only Markup
//
// Shows how to convert a PDF to HTML that contains only the <body> markup by setting
// HtmlSaveOptions.HtmlMarkupGenerationMode to WriteOnlyBodyContent.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;                     // Core PDF API and HtmlSaveOptions are in this namespace
using Aspose.Pdf.Facades;            // Optional, not required for this task

class PdfToHtmlBodyOnly
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputHtmlPath = "output_body.html";

        // Verify input file exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block to ensure deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Configure HTML conversion options:
            // - WriteOnlyBodyContent generates only the <body> markup (no <head>, <html> tags)
            // - RasterImagesSavingMode is set to embed PNG images into the HTML (optional but common)
            HtmlSaveOptions htmlOpts = new HtmlSaveOptions
            {
                HtmlMarkupGenerationMode = HtmlSaveOptions.HtmlMarkupGenerationModes.WriteOnlyBodyContent,
                RasterImagesSavingMode   = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg
            };

            // HTML conversion relies on GDI+ and is Windows‑only.
            // Wrap the save call in a try‑catch to handle non‑Windows platforms gracefully.
            try
            {
                pdfDoc.Save(outputHtmlPath, htmlOpts);
                Console.WriteLine($"HTML body-only file saved to '{outputHtmlPath}'.");
            }
            catch (TypeInitializationException)
            {
                Console.WriteLine("HTML conversion requires GDI+ (Windows). Skipping on this platform.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Conversion failed: {ex.Message}");
            }
        }
    }
}