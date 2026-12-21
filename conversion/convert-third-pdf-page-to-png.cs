// Convert Third PDF Page to PNG with Helvetica Font at 150 DPI
//
// The example loads a PDF, substitutes missing fonts with Helvetica, and renders the third page to
// a PNG image at 150 DPI.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // for FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page3.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // Ensure Helvetica is used for any missing fonts during rendering
                // (Aspose.Pdf does not expose a Document.DefaultFont property; use font substitution instead)
                FontRepository.Substitutions.Clear();
                FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Helvetica"));

                // Create a PNG device with 150 DPI resolution
                Resolution resolution = new Resolution(150);
                PngDevice pngDevice = new PngDevice(resolution);

                // Ensure the third page exists (pages are 1‑based)
                if (pdfDoc.Pages.Count < 3)
                {
                    Console.Error.WriteLine("The document has fewer than 3 pages.");
                    return;
                }

                // Render the third page to a PNG file
                using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
                {
                    // PDF-to-image conversion may require GDI+ (Windows only)
                    // Wrap in try‑catch to handle possible TypeInitializationException on other platforms
                    try
                    {
                        pngDevice.Process(pdfDoc.Pages[3], imageStream);
                    }
                    catch (TypeInitializationException)
                    {
                        Console.WriteLine("Image conversion requires Windows (GDI+). Operation skipped.");
                        return;
                    }
                }
            }

            Console.WriteLine($"Page 3 saved as PNG to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
