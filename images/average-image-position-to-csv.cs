// Calculate Average Image Position in PDF and Export to CSV
//
// The example loads a PDF, uses ImagePlacementAbsorber to collect all image locations, computes the
// average X and Y coordinates of the image centers, and writes the result to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // Needed for ImagePlacementAbsorber

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "image_placements.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Absorb image placement information from all pages
            ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();
            doc.Pages.Accept(absorber);

            double sumX = 0;
            double sumY = 0;
            int imageCount = 0;

            // Iterate over each image placement info (use var to avoid explicit type resolution issues)
            foreach (var info in absorber.ImagePlacements)
            {
                // Rectangle defines the image bounds (lower‑left and upper‑right corners)
                Aspose.Pdf.Rectangle rect = info.Rectangle;

                // Compute the centre point of the image
                double centerX = (rect.LLX + rect.URX) / 2.0;
                double centerY = (rect.LLY + rect.URY) / 2.0;

                sumX += centerX;
                sumY += centerY;
                imageCount++;
            }

            // Calculate averages; handle case with no images
            double avgX = imageCount > 0 ? sumX / imageCount : 0;
            double avgY = imageCount > 0 ? sumY / imageCount : 0;

            // Write results to CSV
            using (StreamWriter writer = new StreamWriter(outputCsvPath))
            {
                writer.WriteLine("AverageX,AverageY");
                writer.WriteLine($"{avgX},{avgY}");
            }

            Console.WriteLine($"Average image position written to '{outputCsvPath}'.");
        }
    }
}
