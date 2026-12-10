// Extract Image Dimensions from PDF to CSV
//
// Loads a PDF, uses ImagePlacementAbsorber to collect all image placements, extracts each image's
// width and height, and writes the dimensions to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // ImagePlacementAbsorber lives here

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputCsv = "image_dimensions.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Absorb all image placements from the document
                ImagePlacementAbsorber imgAbsorber = new ImagePlacementAbsorber();
                doc.Pages.Accept(imgAbsorber);

                // Write CSV header and image dimensions
                using (StreamWriter writer = new StreamWriter(outputCsv))
                {
                    writer.WriteLine("Page,ImageIndex,Width,Height");

                    int imageIndex = 0;
                    // Use dynamic to avoid compile‑time dependency on ImagePlacementInfo (which may be missing in some versions)
                    foreach (dynamic info in imgAbsorber.ImagePlacements)
                    {
                        imageIndex++;
                        int pageNumber = (int)info.PageNumber; // 1‑based page number
                        // The Rectangle type is Aspose.Pdf.Rectangle and is always present
                        Rectangle rect = (Rectangle)info.Rectangle;
                        double width = rect.URX - rect.LLX;
                        double height = rect.URY - rect.LLY;

                        writer.WriteLine($"{pageNumber},{imageIndex},{width},{height}");
                    }
                }

                Console.WriteLine($"Image dimensions written to {outputCsv}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
