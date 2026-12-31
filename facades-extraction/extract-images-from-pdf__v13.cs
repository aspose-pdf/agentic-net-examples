// Extract Images from PDF using PdfExtractor
//
// Shows how to use Aspose.Pdf's PdfExtractor to extract all images from a PDF document and save
// them as PNG files in a specified folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // for ImageFormat
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string imagesFolder = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(imagesFolder);

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Load the PDF document
            extractor.BindPdf(inputPdf);

            // The ExtractImageMode property is not available in the referenced Aspose.Pdf version.
            // It can be omitted because ExtractImage() extracts all images by default.
            // extractor.ExtractImageMode = ExtractImageMode.DefinedInResources; // <-- removed for compatibility

            // Extract all images from the document
            extractor.ExtractImage();

            // Save each extracted image to the Images folder
            int index = 1;
            while (extractor.HasNextImage())
            {
                string imagePath = Path.Combine(imagesFolder, $"Image_{index}.png");
                extractor.GetNextImage(imagePath, ImageFormat.Png);
                Console.WriteLine($"Saved image {index} to '{imagePath}'");
                index++;
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}