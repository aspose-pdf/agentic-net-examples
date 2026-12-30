// Convert PDF Pages to GIF Images
//
// Shows how to load a PDF with Aspose.Pdf, create a GifDevice, and convert each page to a separate
// GIF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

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
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Create a GIF device with the desired resolution (e.g., 300 DPI)
                var gifDevice = new GifDevice(new Resolution(300));

                // Iterate through pages (Aspose.Pdf uses 1‑based indexing)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    string outPath = Path.Combine(outputDir, $"Page_{i}.gif");
                    using (FileStream fs = File.Create(outPath))
                    {
                        // Convert the page to GIF
                        gifDevice.Process(doc.Pages[i], fs);
                    }
                }
            }

            Console.WriteLine("PDF pages have been successfully converted to GIF images.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
