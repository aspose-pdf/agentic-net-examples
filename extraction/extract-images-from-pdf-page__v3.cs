// Extract Images from a Specific PDF Page
//
// Shows how to use ImagePlacementAbsorber to locate all images on page 7 of a PDF and save each
// extracted image as a PNG file.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 7 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 7)
                {
                    Console.Error.WriteLine("The document contains fewer than 7 pages.");
                    return;
                }

                // Create an ImagePlacementAbsorber to locate images on a specific page
                ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();

                // Apply the absorber to page 7
                doc.Pages[7].Accept(absorber);

                // Prepare the output directory
                Directory.CreateDirectory(outputDir);

                int imageIndex = 1;
                // Iterate over each found image placement
                foreach (var placement in absorber.ImagePlacements)
                {
                    // The XImage instance representing the extracted image
                    XImage xImage = placement.Image;

                    // Build a unique file name for each image
                    string outputPath = Path.Combine(outputDir, $"image_{imageIndex}.png");

                    // Save the image as PNG using the XImage.Save overload that accepts a stream and ImageFormat
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        xImage.Save(fs, ImageFormat.Png);
                    }

                    Console.WriteLine($"Saved image {imageIndex} to '{outputPath}'.");
                    imageIndex++;
                }

                if (imageIndex == 1)
                {
                    Console.WriteLine("No images were found on page 7.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
