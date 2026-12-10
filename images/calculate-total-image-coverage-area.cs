// Calculate Total Image Coverage Area in PDF
//
// Loads a PDF, extracts all image placement rectangles using ImagePlacementAbsorber, computes the
// sum of their areas, and writes the total coverage to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // required for ImagePlacementAbsorber and related types

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTextPath = "image_areas.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Absorb image placement information using the core API (no Facades)
                ImagePlacementAbsorber imgAbsorber = new ImagePlacementAbsorber();
                pdfDoc.Pages.Accept(imgAbsorber);

                double totalArea = 0.0;

                // Iterate over each image placement and sum the rectangle areas
                foreach (var placement in imgAbsorber.ImagePlacements) // use var to avoid explicit type resolution issues
                {
                    // The Rectangle type is Aspose.Pdf.Rectangle (fully qualified to avoid ambiguity)
                    Aspose.Pdf.Rectangle rect = placement.Rectangle;

                    // Width and Height are in points (1/72 inch). Area = width * height.
                    double area = rect.Width * rect.Height;
                    totalArea += area;
                }

                // Prepare output
                string result = $"Total image coverage area: {totalArea} square points";

                // Write to console
                Console.WriteLine(result);

                // Write to a text file
                File.WriteAllText(outputTextPath, result);
                Console.WriteLine($"Result written to: {outputTextPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
