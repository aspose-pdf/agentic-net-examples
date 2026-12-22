// Extract Images from PDF and Save as JPEG
//
// Loads a PDF with Aspose.Pdf, iterates through each page, extracts all embedded images, and saves
// them as JPEG files in a designated folder.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string imagesFolder = "images";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(imagesFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                int imageIndex = 1;

                // Iterate over all images on the current page
                foreach (XImage img in page.Resources.Images)
                {
                    // Build a unique file name per page and image
                    string fileName = $"page{pageNum}_img{imageIndex}.jpg";
                    string outputPath = Path.Combine(imagesFolder, fileName);

                    // Save the image as JPEG using XImage.Save(stream, ImageFormat)
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        img.Save(fs, ImageFormat.Jpeg);
                    }

                    Console.WriteLine($"Saved image: {outputPath}");
                    imageIndex++;
                }
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}
