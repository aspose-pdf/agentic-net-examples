// Convert PDF to HTML and Save SVG Images to Folder
//
// Demonstrates converting a PDF document to HTML using Aspose.Pdf while configuring HtmlSaveOptions
// to store generated SVG images in a specified folder.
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
        const string outputHtml = "output.html";
        const string svgFolder = "SvgFolder";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the folder for generated SVG images exists
        Directory.CreateDirectory(svgFolder);

        // Configure HTML save options
        HtmlSaveOptions htmlOptions = new HtmlSaveOptions
        {
            // Store SVG images in the specified folder
            SpecialFolderForSvgImages = svgFolder,
            // Embed raster images as PNG inside the generated SVG
            RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,
            // Embed all resources into the HTML file
            PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
        };

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Save as HTML using the configured options
                pdfDoc.Save(outputHtml, htmlOptions);
            }

            Console.WriteLine($"PDF successfully converted to HTML. SVG images saved in '{svgFolder}'.");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ and is Windows‑only
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion error: {ex.Message}");
        }
    }
}