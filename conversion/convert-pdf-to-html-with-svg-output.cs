// Convert PDF to HTML and Compress SVG Images
//
// Demonstrates converting a PDF to a single HTML file with Aspose.Pdf, moving the generated SVG
// images to a custom folder, and compressing them into .svgz files.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string htmlPath  = "output.html";
        const string svgFolder = "SvgOutput";

        // Verify source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the folder for SVG images exists
        Directory.CreateDirectory(svgFolder);

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(pdfPath))
            {
                // Configure HTML conversion options – use only members that exist in all supported versions
                HtmlSaveOptions htmlOpts = new HtmlSaveOptions
                {
                    // Do not embed resources; keep them as external files
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.NoEmbedding,
                    // Store raster images as external PNG files referenced via SVG (default SVG handling)
                    RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsExternalPngFilesReferencedViaSvg,
                    // Generate a single HTML file (no page splitting)
                    SplitIntoPages = false
                };

                // Perform the conversion
                pdfDoc.Save(htmlPath, htmlOpts);
                Console.WriteLine($"HTML conversion completed: {htmlPath}");
            }

            // After conversion Aspose.Pdf creates a folder named "<htmlFileName>_files"
            // that contains all external resources (including SVG images).
            string defaultResourcesFolder = Path.Combine(
                Path.GetDirectoryName(htmlPath) ?? ".",
                Path.GetFileNameWithoutExtension(htmlPath) + "_files");

            if (Directory.Exists(defaultResourcesFolder))
            {
                // Move every SVG file to the user‑specified folder and compress it.
                foreach (string svgFile in Directory.GetFiles(defaultResourcesFolder, "*.svg"))
                {
                    string fileName = Path.GetFileName(svgFile);
                    string destPath = Path.Combine(svgFolder, fileName);

                    // Move the SVG file
                    File.Move(svgFile, destPath, overwrite: true);

                    // Compress the SVG file (produces a .svgz file) and delete the original.
                    string compressedPath = destPath + ".gz"; // .svgz is essentially a gzipped SVG
                    using (FileStream original = new FileStream(destPath, FileMode.Open, FileAccess.Read))
                    using (FileStream compressed = new FileStream(compressedPath, FileMode.Create, FileAccess.Write))
                    using (GZipStream gzip = new GZipStream(compressed, CompressionLevel.Optimal))
                    {
                        original.CopyTo(gzip);
                    }
                    File.Delete(destPath);
                }

                // Optionally, move any remaining non‑SVG resources (e.g., CSS, images) to the same folder.
                foreach (string otherFile in Directory.GetFiles(defaultResourcesFolder))
                {
                    string fileName = Path.GetFileName(otherFile);
                    string destPath = Path.Combine(svgFolder, fileName);
                    File.Move(otherFile, destPath, overwrite: true);
                }

                // Clean up the now‑empty resources folder
                try { Directory.Delete(defaultResourcesFolder, recursive: true); } catch { }

                Console.WriteLine($"SVG images have been moved to '{svgFolder}' and compressed.");
            }
            else
            {
                Console.WriteLine("No external resources folder was created; no SVG images to process.");
            }
        }
        // HTML conversion relies on GDI+ and is Windows‑only
        catch (TypeInitializationException)
        {
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
