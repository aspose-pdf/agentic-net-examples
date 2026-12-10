// Replace Image and Insert Resized Images in PDF
//
// Demonstrates how to replace an existing image in a PDF, add new images with a fixed width, and
// save the modified document using Aspose.Pdf for .NET.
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
        const string inputPath = "source.pdf";
        const string outputPath = "replaceResize.pdf";
        const string newImagePath = "newImg4.tif";
        const string bannerImagePath = "banner.jpg";
        const double targetWidth = 600.0; // points

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Replacement image not found: {newImagePath}");
            return;
        }
        if (!File.Exists(bannerImagePath))
        {
            Console.Error.WriteLine($"Banner image not found: {bannerImagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work on the first page (page indexing is 1‑based)
            Page page = doc.Pages[1];

            // Replace the 4th image in the page's image resources collection
            // XImageCollection.Replace expects a 1‑based index and a Stream
            using (FileStream newImgStream = File.OpenRead(newImagePath))
            {
                page.Resources.Images.Replace(4, newImgStream);
            }

            // Add the new image as a paragraph so we can control its size
            Image newImgParagraph = new Image
            {
                File = newImagePath,
                FixWidth = targetWidth // set desired width in points
            };
            page.Paragraphs.Add(newImgParagraph);

            // Add the banner image to the page, also using the Image paragraph type
            Image bannerParagraph = new Image
            {
                File = bannerImagePath,
                FixWidth = targetWidth // optional: set width for the banner as well
            };
            page.Paragraphs.Add(bannerParagraph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
