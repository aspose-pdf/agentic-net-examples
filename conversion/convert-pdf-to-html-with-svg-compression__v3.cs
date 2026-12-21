// Convert PDF to HTML with external SVG images
//
// Demonstrates converting a PDF document to a single HTML file while exporting vector graphics as
// SVG files (with raster images embedded as compressed PNG) and moving them to a dedicated folder.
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
        const string svgFolder  = "SvgExport";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the folder for SVG images exists
        Directory.CreateDirectory(svgFolder);

        try
        {
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Configure HTML conversion – use only members that exist in all supported Aspose.Pdf versions
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Do not embed parts into the HTML file; keep them external (default behaviour)
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.NoEmbedding,
                    // Store raster images as PNG files embedded into the generated SVG
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsPngImagesEmbeddedIntoSvg,
                    // Keep the whole document in a single HTML file
                    SplitIntoPages = false
                };

                pdfDoc.Save(outputHtml, htmlOpts);
                Console.WriteLine($"HTML saved to '{outputHtml}'.");

                // ---------------------------------------------------------------------
                // Move generated SVG (and any associated PNG) files to the required folder.
                // Aspose.Pdf creates a folder named "<htmlFileName>_files" next to the HTML.
                // ---------------------------------------------------------------------
                string defaultImgFolder = Path.Combine(
                    Path.GetDirectoryName(outputHtml) ?? "",
                    Path.GetFileNameWithoutExtension(outputHtml) + "_files");

                if (Directory.Exists(defaultImgFolder))
                {
                    foreach (string filePath in Directory.GetFiles(defaultImgFolder))
                    {
                        string ext = Path.GetExtension(filePath).ToLowerInvariant();
                        // Only move SVG and PNG files (the PNGs are the raster images inside SVG)
                        if (ext == ".svg" || ext == ".png")
                        {
                            string destPath = Path.Combine(svgFolder, Path.GetFileName(filePath));
                            File.Move(filePath, destPath, overwrite: true);
                        }
                    }
                    // Clean up the now‑empty folder created by Aspose.Pdf
                    try { Directory.Delete(defaultImgFolder, recursive: true); } catch { /* ignore */ }
                    Console.WriteLine($"SVG (and PNG) images moved to '{svgFolder}'.");
                }
                else
                {
                    Console.WriteLine("No external image folder was created by Aspose.Pdf; SVG images may be embedded directly in the HTML.");
                }
            }
        }
        catch (TypeInitializationException)
        {
            // HTML conversion uses GDI+ and is Windows‑only
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            Console.WriteLine("GDI+ library not found. HTML conversion is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
