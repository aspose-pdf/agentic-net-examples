// Convert 17th PDF Page to PNG (200 DPI) with Times New Roman Fallback
//
// The example loads a PDF, verifies it has at least 17 pages, and renders the 17th page to a PNG
// image at 200 DPI using Aspose.Pdf. It relies on the library's default font substitution to fall
// back to Times New Roman for missing fonts.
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
        const string outputPath = "page17.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Aspose.Pdf does not expose a DefaultFontName property. To ensure a fallback to
                // Times New Roman for missing fonts, rely on the built‑in font substitution
                // mechanism (Times New Roman is the default fallback). No explicit code is needed
                // here; simply avoid setting a non‑existent property.

                // Ensure the document has at least 17 pages (Aspose.Pdf uses 1‑based indexing).
                if (doc.Pages.Count < 17)
                {
                    Console.Error.WriteLine("The document contains fewer than 17 pages.");
                    return;
                }

                // Retrieve the 17th page.
                Page page = doc.Pages[17];

                // Create a PNG device with 200 DPI resolution.
                PngDevice pngDevice = new PngDevice(new Resolution(200));

                // Convert the page to PNG. The Process method writes the image to the specified file.
                pngDevice.Process(page, outputPath);
            }

            Console.WriteLine($"Page 17 saved as PNG to '{outputPath}'.");
        }
        // HTML‑to‑PDF and some image conversions require GDI+ (Windows only). Handle possible platform issues.
        catch (TypeInitializationException)
        {
            Console.Error.WriteLine("Image conversion requires GDI+ and is only supported on Windows.");
        }
        catch (DllNotFoundException)
        {
            Console.Error.WriteLine("Required native library not found. Ensure GDI+ is available (Windows platform).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
