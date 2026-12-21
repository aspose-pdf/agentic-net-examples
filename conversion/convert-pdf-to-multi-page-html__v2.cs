// Convert PDF to Multi‑Page HTML
//
// Shows how to convert a PDF into separate HTML files for each page by enabling SplitIntoPages in
// HtmlSaveOptions using Aspose.Pdf.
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
        const string outputHtmlDir = "output_html";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists; each page will be saved as a separate HTML file.
        Directory.CreateDirectory(outputHtmlDir);

        try
        {
            // Load the PDF inside a using block for deterministic disposal.
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Configure HTML save options to split the PDF into separate pages.
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    SplitIntoPages        = true,
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,
                    PartsEmbeddingMode     = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
                };

                // The HtmlSaveOptions.SplitIntoPages option causes one HTML file per page.
                // The output path should be a folder; Aspose.Pdf will create files like "output_html_page1.html".
                string htmlOutputPath = Path.Combine(outputHtmlDir, "output.html");

                // HTML conversion on non‑Windows platforms requires GDI+ and will throw TypeInitializationException.
                // Wrap the save call to handle that scenario gracefully.
                try
                {
                    pdfDoc.Save(htmlOutputPath, htmlOpts);
                    Console.WriteLine($"PDF successfully converted to multi‑page HTML in folder: {outputHtmlDir}");
                }
                catch (TypeInitializationException)
                {
                    Console.WriteLine("HTML conversion requires GDI+ (Windows only). Skipping on this platform.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}