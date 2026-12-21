// Convert PDF Pages to PNG Images at 300 DPI
//
// Shows how to load a PDF and export each page as a separate PNG file using Aspose.Pdf's PngDevice
// with a 300 DPI resolution.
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
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "PagesPng";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Set the desired resolution (300 DPI)
                Resolution resolution = new Resolution(300);

                // Iterate using 1‑based page indexing (Aspose.Pdf requirement)
                for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
                {
                    // Create a PNG device with the specified resolution (devices are not IDisposable)
                    PngDevice pngDevice = new PngDevice(resolution)
                    {
                        // Optional: make background transparent
                        TransparentBackground = true
                    };

                    // Prepare output file path for the current page
                    string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");

                    // Convert the page to PNG and write to file
                    using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
                    {
                        pngDevice.Process(pdfDoc.Pages[pageNumber], imageStream);
                    }

                    Console.WriteLine($"Saved page {pageNumber} as PNG → {outputPath}");
                }
            }
        }
        catch (TypeInitializationException)
        {
            // PNG conversion relies on GDI+ which is Windows‑only
            Console.WriteLine("PNG conversion requires GDI+ and is only supported on Windows platforms.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
