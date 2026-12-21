// Convert PDF to Multi-Page HTML with SVG Assets
//
// Demonstrates converting a PDF to HTML with each page saved as a separate file and external SVG
// images stored in a dedicated folder.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string htmlPath = "output.html";
        const string svgFolder = "SvgAssets";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Ensure the folder for SVG assets exists
        Directory.CreateDirectory(svgFolder);

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Configure HTML conversion options – use only members that exist in all supported versions
                var htmlOpts = new HtmlSaveOptions
                {
                    // Generate one HTML file per PDF page
                    SplitIntoPages = true,

                    // Do not embed images; let Aspose write them as external files
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.NoEmbedding,

                    // Save raster images as external PNG files referenced from SVG
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsExternalPngFilesReferencedViaSvg
                };

                // Perform the conversion
                doc.Save(htmlPath, htmlOpts);
                Console.WriteLine($"Conversion complete. HTML pages saved to '{htmlPath}'.");
            }

            // After conversion, move any generated SVG files to the dedicated folder
            string assetsFolder = Path.Combine(
                Path.GetDirectoryName(htmlPath) ?? string.Empty,
                Path.GetFileNameWithoutExtension(htmlPath) + "_files");

            if (Directory.Exists(assetsFolder))
            {
                foreach (string svgFile in Directory.GetFiles(assetsFolder, "*.svg"))
                {
                    string destPath = Path.Combine(svgFolder, Path.GetFileName(svgFile));
                    if (File.Exists(destPath))
                    {
                        File.Delete(destPath);
                    }
                    File.Move(svgFile, destPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
