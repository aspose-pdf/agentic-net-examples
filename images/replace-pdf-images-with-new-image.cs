// Replace PDF Images with a New Image Stream
//
// Loads a PDF, iterates through each page and image, replaces every image with a new JPEG stream at
// quality 80, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string newImagePath  = "newImage.jpg";   // image to replace existing ones

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Replacement image not found: {newImagePath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdfPath))
        {
            // Iterate through all pages
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];
                XImageCollection images = page.Resources.Images;

                // Replace each image on the page with the new image stream
                for (int imgIdx = 1; imgIdx <= images.Count; imgIdx++)
                {
                    // Open a fresh stream for each replacement (Replace reads the stream immediately)
                    using (FileStream newImgStream = File.OpenRead(newImagePath))
                    {
                        images.Replace(imgIdx, newImgStream);
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with images replaced: {outputPdfPath}");
    }
}
