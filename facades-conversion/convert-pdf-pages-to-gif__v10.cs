// Convert PDF Pages to GIF using PdfConverter
//
// Demonstrates loading a PDF, registering custom fonts, setting a page range and resolution, and
// converting the selected pages to GIF images with PdfConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputFolder = "GifPages";
        const string fontsFolder = "fonts";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Register custom fonts – in recent Aspose.Pdf versions the AddFontFolder overload was removed.
        // We register each font file as a substitution (wild‑card "*" maps any missing font to the first available font).
        if (Directory.Exists(fontsFolder))
        {
            var fontFiles = Directory.GetFiles(fontsFolder, "*.ttf", SearchOption.AllDirectories);
            foreach (var fontFile in fontFiles)
            {
                // SimpleFontSubstitution maps a font name pattern to a physical font file.
                // Using "*" ensures that any missing font will fall back to this font.
                FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", fontFile));
            }
        }

        Directory.CreateDirectory(outputFolder);

        // Convert pages 2‑3 to GIF images using PdfConverter
        using (PdfConverter converter = new PdfConverter())
        {
            converter.BindPdf(pdfPath);
            converter.StartPage = 2;               // first page to convert (1‑based)
            converter.EndPage   = 3;               // last page to convert
            converter.Resolution = new Resolution(72); // DPI – requires Aspose.Pdf.Devices.Resolution

            // Perform the conversion – this populates the internal image queue
            converter.DoConvert();

            int currentPage = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputFolder, $"Page_{currentPage}.gif");
                // GetNextImage writes the image directly to the file system.
                converter.GetNextImage(outPath, ImageFormat.Gif);
                currentPage++;
            }
        }

        Console.WriteLine("Pages 2‑3 have been converted to GIF images.");
    }
}
