// Render 10th PDF Page to PNG with Times New Roman Fallback
//
// Demonstrates rendering the 10th page of a PDF to a PNG image at 300 DPI while providing a Times
// New Roman fallback for any missing fonts.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page10.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register Times New Roman as a fallback for any missing font.
        string tnrPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
        if (File.Exists(tnrPath))
        {
            // Use SimpleFontSubstitution to map any missing font ("*") to Times New Roman.
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", tnrPath));
        }
        // No need to set FontRepository.DefaultFontName – it is null by default.

        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 10 pages (1‑based indexing)
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("Document has fewer than 10 pages.");
                return;
            }

            // Retrieve the 10th page
            Page page = doc.Pages[10];

            // Create a PNG device with 300 DPI resolution (devices are not IDisposable)
            PngDevice pngDevice = new PngDevice(new Resolution(300));

            // Render the page to a PNG file
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
            {
                pngDevice.Process(page, outStream);
            }
        }

        Console.WriteLine($"Page 10 rendered to PNG at {outputPath}");
    }
}
