// Add PDF Page Stamp and Extract Stamp Image
//
// Shows how to apply a page from another PDF as a stamp to the first page of a document and then
// extract the image used in that stamp page.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampPdf = "stamp.pdf";
        const string outputPdf = "output.pdf";
        const string extractedImagePath = "stamp_image.png";

        if (!File.Exists(inputPdf) || !File.Exists(stampPdf))
        {
            Console.Error.WriteLine("Input PDF or stamp PDF not found.");
            return;
        }

        // Load the source PDF and the PDF that will be used as a stamp
        using (Document doc = new Document(inputPdf))
        using (Document stampDoc = new Document(stampPdf))
        {
            // Create a stamp that uses the first page of the stamp PDF (PdfPageStamp expects a Page instance)
            PdfPageStamp pageStamp = new PdfPageStamp(stampDoc.Pages[1]);

            // Apply the stamp to the first page of the target document (1‑based index)
            doc.Pages[1].AddStamp(pageStamp);

            // -----------------------------------------------------------------
            // Extract the image that composes the stamp page.
            // Use ImagePlacementAbsorber to retrieve the image(s) from the stamp PDF page.
            // -----------------------------------------------------------------
            ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();
            stampDoc.Pages[1].Accept(absorber);

            if (absorber.ImagePlacements.Count > 0)
            {
                // The first image placement is taken as the stamp image.
                XImage xImage = absorber.ImagePlacements[0].Image;
                // Save the image to a file. XImage.Save expects a Stream in this API version.
                using (FileStream imgStream = File.Create(extractedImagePath))
                {
                    xImage.Save(imgStream);
                }
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        Console.WriteLine($"Extracted stamp image saved to '{extractedImagePath}'.");
    }
}
