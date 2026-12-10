// Apply Stencil Mask to All Images in a PDF
//
// Loads a PDF, gathers every image placement with ImagePlacementAbsorber, applies a monochrome
// stencil mask to each image, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string maskImagePath = "mask.png"; // stencil mask image (monochrome)
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(maskImagePath))
        {
            Console.Error.WriteLine($"Mask image not found: {maskImagePath}");
            return;
        }

        // Load the mask image into a byte array once – AddStencilMask expects a Stream.
        byte[] maskBytes = File.ReadAllBytes(maskImagePath);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Collect all image placements in the document
            var imgAbsorber = new ImagePlacementAbsorber();
            doc.Pages.Accept(imgAbsorber);

            // Apply the stencil mask to every image found in the PDF
            foreach (ImagePlacement placement in imgAbsorber.ImagePlacements)
            {
                XImage img = placement.Image;
                // AddStencilMask expects a Stream, so provide a fresh MemoryStream for each call
                using (var maskStream = new MemoryStream(maskBytes))
                {
                    img.AddStencilMask(maskStream);
                }
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with stencil masks applied: {outputPdfPath}");
    }
}
