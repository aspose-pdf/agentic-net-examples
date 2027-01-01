// Extract Images from PDF and Create CSV Manifest
//
// Shows how to load a PDF with Aspose.Pdf, extract each page's images to PNG files, and generate a
// CSV manifest that maps image file names to their page numbers.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Drawing.Imaging;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string imagesFolder = "ExtractedImages";
        const string csvPath = "image_manifest.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Ensure the folder for extracted images exists.
        Directory.CreateDirectory(imagesFolder);

        // Load the PDF and walk through each page's image resources.
        var document = new Document(pdfPath);
        int pageCount = document.Pages.Count;
        for (int pageNumber = 1; pageNumber <= pageCount; pageNumber++)
        {
            XImageCollection images = document.Pages[pageNumber].Resources.Images;
            int imageIndex = 0;
            foreach (string imageName in images.Names)
            {
                // Save every image as PNG with a deterministic name: image_{page}_{index}.png
                imageIndex++;
                string fileName = $"image_{pageNumber}_{imageIndex}.png";
                string fullPath = Path.Combine(imagesFolder, fileName);
                using (var fs = File.Create(fullPath))
                {
                    images[imageName].Save(fs, ImageFormat.Png);
                }
            }
        }

        // Generate a CSV manifest containing image file names and their page numbers.
        using (var writer = new StreamWriter(csvPath, false, Encoding.UTF8))
        {
            writer.WriteLine("ImageName,PageNumber");
            foreach (string filePath in Directory.GetFiles(imagesFolder))
            {
                string fileName = Path.GetFileName(filePath);
                int pageNumber = ParsePageNumberFromFileName(fileName);
                writer.WriteLine($"{fileName},{pageNumber}");
            }
        }

        Console.WriteLine($"Images extracted to '{imagesFolder}'.");
        Console.WriteLine($"CSV manifest saved to '{csvPath}'.");
    }

    // Parses the page number from the image file name produced by this program.
    // Expected pattern: image_{page}_{index}.ext (page is 1‑based).
    static int ParsePageNumberFromFileName(string fileName)
    {
        string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        string[] parts = nameWithoutExt.Split('_');
        if (parts.Length >= 3 && int.TryParse(parts[1], out int page))
        {
            return page; // already 1‑based
        }
        return -1; // Unknown page.
    }
}
