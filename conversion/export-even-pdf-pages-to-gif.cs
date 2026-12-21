// Convert Even PDF Pages to GIF Images
//
// Demonstrates how to generate GIF images for every even-numbered page of a PDF at 300 DPI using
// Aspose.Pdf.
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
        const string outputDir = "EvenPageGifs";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Load PDF with deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Create a single GifDevice (devices are not IDisposable)
                Resolution resolution = new Resolution(300);
                GifDevice gifDevice = new GifDevice(resolution);

                // Pages are 1‑based; process only even pages
                for (int i = 2; i <= doc.Pages.Count; i += 2)
                {
                    Page page = doc.Pages[i];
                    string outputPath = Path.Combine(outputDir, $"page_{i}.gif");

                    // Dispose only the stream; the device does not need disposal
                    using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        gifDevice.Process(page, outStream);
                    }
                }
            }

            Console.WriteLine("GIF images for even pages saved successfully.");
        }
        // GIF conversion relies on GDI+, which is Windows‑only
        catch (TypeInitializationException)
        {
            Console.WriteLine("GIF conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (DllNotFoundException)
        {
            Console.WriteLine("GDI+ library not found. GIF conversion is Windows‑only.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
