// Convert PDF Pages to GIF Images
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its pages, and save each page as an
// individual GIF file using GifDevice.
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
        const string outputPattern = "page_{0}.gif"; // each page will be saved as a GIF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Document implements IDisposable, so we can use a using block for it.
            using (Document pdfDoc = new Document(inputPath))
            {
                int pageCount = pdfDoc.Pages.Count;

                // Desired resolution for rasterized images
                var resolution = new Resolution(300);

                // GifDevice is a concrete device but does NOT implement IDisposable.
                // Instantiate it once and reuse it for all pages.
                var gifDevice = new GifDevice(resolution);

                for (int pageNumber = 1; pageNumber <= pageCount; pageNumber++)
                {
                    string outPath = string.Format(outputPattern, pageNumber);

                    // Only the stream needs to be disposed.
                    using (var outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    {
                        gifDevice.Process(pdfDoc.Pages[pageNumber], outStream);
                    }
                }
            }

            Console.WriteLine("PDF pages successfully converted to GIF images.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
