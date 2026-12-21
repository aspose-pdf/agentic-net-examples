// Convert PDF to HTML with SVG Images in a Custom Folder
//
// Shows how to convert a PDF to HTML using Aspose.Pdf, embed raster images as PNG inside SVG, move
// the generated SVG files to a specified folder, and update the HTML links accordingly.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string outputHtml = "output.html";
        const string svgFolder  = "svg_images";

        // Verify source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the folder for SVG images exists
        Directory.CreateDirectory(svgFolder);

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Configure HTML conversion options
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Embed raster images as PNG inside the generated SVG
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,
                    // Keep default folder handling – we will relocate SVG files afterwards
                    SplitIntoPages = false
                };

                // Save as HTML; the HtmlSaveOptions forces HTML output even though the extension is .html
                pdfDoc.Save(outputHtml, htmlOpts);
                Console.WriteLine($"PDF successfully converted to HTML: {outputHtml}");

                // -----------------------------------------------------------------
                // Move generated SVG files to the custom folder and update HTML links
                // -----------------------------------------------------------------
                string defaultImagesFolder = Path.Combine(
                    Path.GetDirectoryName(outputHtml) ?? string.Empty,
                    Path.GetFileNameWithoutExtension(outputHtml) + "_files");

                if (Directory.Exists(defaultImagesFolder))
                {
                    // Move each SVG file to the custom folder
                    foreach (string svgFile in Directory.GetFiles(defaultImagesFolder, "*.svg"))
                    {
                        string destPath = Path.Combine(svgFolder, Path.GetFileName(svgFile));
                        File.Move(svgFile, destPath, true);
                    }

                    // Update HTML references from the default folder name to the custom folder name
                    string htmlContent = File.ReadAllText(outputHtml);
                    string defaultFolderName = Path.GetFileName(defaultImagesFolder);
                    htmlContent = htmlContent.Replace(defaultFolderName + "/", svgFolder + "/");
                    File.WriteAllText(outputHtml, htmlContent);

                    // Clean up the now‑empty default folder
                    if (Directory.GetFiles(defaultImagesFolder).Length == 0 && Directory.GetDirectories(defaultImagesFolder).Length == 0)
                    {
                        Directory.Delete(defaultImagesFolder);
                    }
                }
            }
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ and is only supported on Windows
            Console.WriteLine("HTML conversion requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}
