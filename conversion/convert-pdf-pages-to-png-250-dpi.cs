// Convert PDF Pages 5-7 to PNG Images at 250 DPI
//
// Demonstrates loading a PDF with Aspose.Pdf, rendering pages 5 through 7 to PNG images at 250 DPI,
// and saving the images to a specified folder.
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
        const string outputFolder = "PagesPNG";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            using (Document doc = new Document(inputPath))
            {
                if (doc.Pages.Count < 7)
                {
                    Console.Error.WriteLine("Document has fewer than 7 pages.");
                    return;
                }

                // Devices (e.g., PngDevice) are concrete but do NOT implement IDisposable.
                // Instantiate them directly and dispose only the streams you open.
                var pngDevice = new PngDevice(new Resolution(250));

                for (int i = 5; i <= 7; i++)
                {
                    Page page = doc.Pages[i];
                    string outPath = Path.Combine(outputFolder, $"Page_{i}.png");
                    using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    {
                        pngDevice.Process(page, outStream);
                    }
                    Console.WriteLine($"Saved page {i} as {outPath}");
                }
            }
        }
        catch (TypeInitializationException)
        {
            Console.WriteLine("PNG conversion requires GDI+ and is only supported on Windows.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
