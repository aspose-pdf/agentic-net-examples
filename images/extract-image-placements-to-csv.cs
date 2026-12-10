// Extract Image Placements from PDF to CSV
//
// Loads a PDF, uses ImagePlacementAbsorber to collect each image's location, and writes the page
// number and rectangle coordinates to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // ImagePlacementAbsorber resides in this namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "image_placements.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Absorb image placement information from the whole document
            ImagePlacementAbsorber imgAbsorber = new ImagePlacementAbsorber();
            pdfDoc.Pages.Accept(imgAbsorber);

            // Open CSV for writing (overwrites if exists)
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // Write CSV header
                writer.WriteLine("PageNumber,LLX,LLY,URX,URY");

                // Iterate over each image placement
                foreach (ImagePlacement placement in imgAbsorber.ImagePlacements)
                {
                    // The page number is obtained via the Page property of the placement
                    int pageNumber = placement.Page.Number;

                    // The rectangle describing the image location on the page
                    Aspose.Pdf.Rectangle rect = placement.Rectangle;

                    // Write a CSV line with page number and rectangle coordinates
                    writer.WriteLine($"{pageNumber},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                }
            }

            Console.WriteLine($"Image placement data written to '{outputCsvPath}'.");
        }
    }
}
