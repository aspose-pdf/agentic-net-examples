// Render PDF Pages to 300 DPI JPEG Images
//
// Shows how to load a PDF with Aspose.Pdf, set a 300 DPI resolution, and render each page to a
// separate JPEG file.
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
        const string outputDir = "RenderedPages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // Set rendering resolution to 300 DPI (once, reused for all pages)
                Resolution resolution = new Resolution(300);
                // JpegDevice does NOT implement IDisposable, so instantiate without using
                JpegDevice jpegDevice = new JpegDevice(resolution);

                // Pages are 1‑based; iterate accordingly
                for (int i = 1; i <= pdfDoc.Pages.Count; i++)
                {
                    string outPath = System.IO.Path.Combine(outputDir, $"page_{i}.jpg");
                    // Render the current page to a JPEG file
                    jpegDevice.Process(pdfDoc.Pages[i], outPath);
                }
            }

            Console.WriteLine($"All pages rendered to JPEG in '{outputDir}'.");
        }
        // Image rendering relies on GDI+ and is Windows‑only
        catch (TypeInitializationException)
        {
            Console.WriteLine("Image rendering requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            Console.WriteLine("GDI+ library not found. Image rendering is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
