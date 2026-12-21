// Convert PDF to Separate HTML Pages
//
// Shows how to convert a PDF document to HTML using Aspose.Pdf and split each PDF page into its own
// HTML file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "HtmlPages";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Configure HTML save options: split each page into a separate HTML file
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    SplitIntoPages = true,
                    // Embed images as PNG inside SVG to keep HTML self‑contained
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,
                    // Embed all resources (CSS, fonts) into the HTML files
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
                };

                // Save will generate output.html, output_1.html, output_2.html, ... in the folder
                string outputPath = Path.Combine(outputFolder, "output.html");
                pdfDoc.Save(outputPath, htmlOpts);
                Console.WriteLine($"HTML pages saved to folder: {outputFolder}");
            }
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ and is Windows‑only
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}