// Extract Images from Specific PDF Page Using ImagePlacementAbsorber
//
// The example opens a PDF, applies ImagePlacementAbsorber to page 14 to capture all image
// placements, and saves each extracted image as a PNG file with filenames that include the page
// number.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "ExtractedImages";
        const int targetPageNumber = 14; // page to process (1‑based index)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Open the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that the requested page exists (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < targetPageNumber)
                {
                    Console.Error.WriteLine($"Document has fewer than {targetPageNumber} pages.");
                    return;
                }

                // Create an absorber that captures image placements on the target page
                ImagePlacementAbsorber imgAbsorber = new ImagePlacementAbsorber();

                // Apply the absorber to the target page
                doc.Pages[targetPageNumber].Accept(imgAbsorber);

                // Save each extracted image with a filename that includes the page number
                int imgIndex = 1;
                foreach (ImagePlacement placement in imgAbsorber.ImagePlacements)
                {
                    // Build a filename like "image_page14_1.png"
                    string fileName = Path.Combine(outputDir,
                        $"image_page{targetPageNumber}_{imgIndex}.png");

                    // Write the image to disk using the Aspose.Pdf.Image.Save method
                    using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                    {
                        placement.Image.Save(fs, ImageFormat.Png);
                    }

                    Console.WriteLine($"Saved: {fileName}");
                    imgIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
