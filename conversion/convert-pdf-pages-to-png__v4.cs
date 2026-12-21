// Export PDF Pages to PNG Images at 150 DPI
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating each page, and rasterizing them to 150‑DPI
// PNG files saved in a specified directory.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "Pages";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Define 150 DPI resolution for rasterization
                Resolution resolution = new Resolution(150);

                // Create PNG device with the specified resolution
                PngDevice pngDevice = new PngDevice(resolution);

                // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    string outPath = Path.Combine(outputDir, $"page_{i}.png");

                    // Save each page as a PNG file using a FileStream inside a using block
                    using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    {
                        pngDevice.Process(doc.Pages[i], outStream);
                    }
                }
            }

            Console.WriteLine("All pages have been exported as PNG images.");
        }
        // PNG conversion relies on GDI+; handle Windows‑only limitation gracefully
        catch (TypeInitializationException)
        {
            Console.WriteLine("PNG conversion requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            Console.WriteLine("GDI+ library not found. PNG conversion is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}