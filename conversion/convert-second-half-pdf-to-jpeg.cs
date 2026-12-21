// Convert Second Half of PDF to JPEG Images at 350 DPI
//
// Loads a PDF, selects the pages in its second half, and saves each page as a high‑resolution (350
// DPI) JPEG image using Aspose.Pdf.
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
        const string outputDir = "SecondHalfImages";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                int totalPages = doc.Pages.Count;

                // Determine the first page of the second half (1‑based indexing)
                int startPage = totalPages / 2 + 1;

                // Set resolution to 350 DPI
                Resolution resolution = new Resolution(350);

                // JPEG device with max quality (100)
                JpegDevice jpegDevice = new JpegDevice(resolution, 100);

                // Iterate over the second half of the document
                for (int i = startPage; i <= totalPages; i++)
                {
                    string outPath = Path.Combine(outputDir, $"page_{i}.jpg");

                    // Convert each page to JPEG and write directly to file
                    using (FileStream imageStream = new FileStream(outPath, FileMode.Create))
                    {
                        jpegDevice.Process(doc.Pages[i], imageStream);
                    }
                }
            }

            Console.WriteLine("JPEG images for the second half of the PDF have been saved.");
        }
        // Image conversion may require GDI+ (Windows only)
        catch (TypeInitializationException)
        {
            Console.WriteLine("Image conversion requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}