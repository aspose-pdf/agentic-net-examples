// Convert PDF Pages to GIF Images
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, and save every page as a 72
// DPI GIF file while handling platform‑specific GDI+ limitations.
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
        const string outputDir = "GifPages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];
                    string outPath = Path.Combine(outputDir, $"Page_{i}.gif");

                    try
                    {
                        // Image devices are concrete and not disposable. Use Process(page, stream).
                        var gifDevice = new GifDevice(new Resolution(72));
                        using (FileStream fs = File.Create(outPath))
                        {
                            gifDevice.Process(page, fs);
                        }
                        Console.WriteLine($"Saved: {outPath}");
                    }
                    catch (TypeInitializationException)
                    {
                        // GDI+ not available on non‑Windows platforms
                        Console.WriteLine($"GIF conversion requires Windows. Skipping page {i}.");
                        // Continue with next pages instead of breaking the whole loop
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
