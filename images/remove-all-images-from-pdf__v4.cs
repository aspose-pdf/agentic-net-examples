// Remove All Images from a PDF using ImagePlacementAbsorber
//
// The example loads a PDF, uses ImagePlacementAbsorber to gather all image placements, deletes each
// image from its page resources, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Collect all image placements in the document
            ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();
            doc.Pages.Accept(absorber);

            // Delete each image that was found
            foreach (ImagePlacement placement in absorber.ImagePlacements)
            {
                // Get the page that contains the image via the Page property
                Page page = doc.Pages[placement.Page.Number];

                // Ensure the image reference is valid before deletion
                if (placement.Image != null && !string.IsNullOrEmpty(placement.Image.Name))
                {
                    // Remove the image from the page's image resources
                    page.Resources.Images.Delete(placement.Image.Name);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
