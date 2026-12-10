// Replace PDF Images with Higher‑Resolution Stream
//
// Demonstrates loading a PDF, collecting all image placements using ImagePlacementAbsorber,
// replacing each image with a higher‑resolution image stream, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "output.pdf";
        const string highResImgPath = "highres.jpg";   // higher‑quality image to replace each occurrence

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(highResImgPath))
        {
            Console.Error.WriteLine($"High‑resolution image not found: {highResImgPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPdfPath))
            {
                // Absorb all image placements in the document
                Aspose.Pdf.ImagePlacementAbsorber absorber = new Aspose.Pdf.ImagePlacementAbsorber();
                doc.Pages.Accept(absorber);

                // Replace each found image with the higher‑quality image stream
                foreach (Aspose.Pdf.ImagePlacement placement in absorber.ImagePlacements)
                {
                    using (FileStream highResStream = new FileStream(highResImgPath, FileMode.Open, FileAccess.Read))
                    {
                        // Replace the image at this placement with the new stream
                        placement.Replace(highResStream);
                    }
                }

                // Save the modified PDF
                doc.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF saved with replaced images to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}