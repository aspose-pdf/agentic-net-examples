// Extract Images from PDF using PdfExtractor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfExtractor to iterate through all images in a PDF
// and save each one to a specified folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputFolder = "PdfImages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Load the PDF document
            extractor.BindPdf(pdfPath);

            // Prepare the extractor to retrieve images
            extractor.ExtractImage();

            int imageCounter = 1;
            // Iterate through all images in the PDF
            while (extractor.HasNextImage())
            {
                string imagePath = Path.Combine(outputFolder, $"Image_{imageCounter}.png");
                // Save the current image to the specified file
                extractor.GetNextImage(imagePath);
                Console.WriteLine($"Saved image {imageCounter} to '{imagePath}'");
                imageCounter++;
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}