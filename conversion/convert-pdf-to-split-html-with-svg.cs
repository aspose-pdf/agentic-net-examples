// Convert PDF to Split HTML with External SVG Images and GZip Compression
//
// The example loads a PDF, converts it to HTML with one file per page, saves vector graphics as
// external SVG files, moves them to a specified folder and compresses each SVG using GZip.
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
        const string inputPdfPath = "input.pdf";
        const string outputHtmlPath = "output.html";
        const string svgFolder = "svg_images";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the folder for external SVG files exists
        Directory.CreateDirectory(svgFolder);

        // Configure HTML conversion options – use only members that exist in all supported Aspose.Pdf versions
        var htmlOptions = new HtmlSaveOptions
        {
            // One HTML file per PDF page
            SplitIntoPages = true,

            // Save raster images as external PNG files referenced via SVG (keeps vector quality)
            RasterImagesSavingMode = HtmlSaveOptions.RasterImagesSavingModes.AsExternalPngFilesReferencedViaSvg,

            // Do not embed parts – we will handle SVG files ourselves
            PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.NoEmbedding
        };

        try
        {
            // Load the PDF and convert to HTML using the options above
            using (var pdfDoc = new Document(inputPdfPath))
            {
                pdfDoc.Save(outputHtmlPath, htmlOptions);
            }

            // Aspose.Pdf creates a folder named "<htmlFileName>_files" next to the HTML file.
            // Move all generated SVG files to the user‑specified folder and compress them.
            string defaultImagesFolder = Path.Combine(
                Path.GetDirectoryName(outputHtmlPath) ?? string.Empty,
                Path.GetFileNameWithoutExtension(outputHtmlPath) + "_files");

            if (Directory.Exists(defaultImagesFolder))
            {
                foreach (string svgFile in Directory.GetFiles(defaultImagesFolder, "*.svg"))
                {
                    // Move SVG to the target folder
                    string destPath = Path.Combine(svgFolder, Path.GetFileName(svgFile));
                    File.Move(svgFile, destPath, overwrite: true);

                    // Compress the SVG using GZip (result: *.svg.gz)
                    string compressedPath = destPath + ".gz";
                    using (FileStream originalFile = new FileStream(destPath, FileMode.Open, FileAccess.Read))
                    using (FileStream compressedFile = new FileStream(compressedPath, FileMode.Create, FileAccess.Write))
                    using (var compressionStream = new GZipStream(compressedFile, CompressionLevel.Optimal))
                    {
                        originalFile.CopyTo(compressionStream);
                    }

                    // Optionally delete the original uncompressed SVG file
                    File.Delete(destPath);
                }
            }

            Console.WriteLine("PDF successfully converted to HTML with split pages.");
            Console.WriteLine($"HTML file: {outputHtmlPath}");
            Console.WriteLine($"Compressed SVG images saved to folder: {svgFolder}");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion relies on GDI+ and is Windows‑only
            Console.WriteLine("HTML conversion requires Windows (GDI+). Skipping on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
