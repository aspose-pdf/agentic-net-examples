// Sum Image Widths in PDF Using ImagePlacementAbsorber
//
// Loads a PDF, extracts all image placements with ImagePlacementAbsorber, sums the widths of their
// rectangles, and writes the total to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "image_width_sum.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Absorb image placement information from all pages.
            ImagePlacementAbsorber imgAbsorber = new ImagePlacementAbsorber();
            doc.Pages.Accept(imgAbsorber);

            double totalWidth = 0.0;

            // Iterate over each found image placement using implicit typing to avoid
            // a direct reference to the ImagePlacementInfo type (which may reside in a
            // different namespace depending on the Aspose.PDF version).
            foreach (var placement in imgAbsorber.ImagePlacements)
            {
                // The rectangle defines the location and size of the image on the page.
                Aspose.Pdf.Rectangle rect = placement.Rectangle;

                // Accumulate the width of the rectangle.
                totalWidth += rect.Width;
            }

            // Write the computed total width to a text file.
            File.WriteAllText(outputTxtPath, $"Total image width: {totalWidth}");
        }

        Console.WriteLine($"Image width sum written to '{outputTxtPath}'.");
    }
}
