// Count and Extract Images from First PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, count the images on the first page, write the count to a
// text file, and extract each image as a JPEG file.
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
        const string inputPdfPath  = "input.pdf";
        const string outputTxtPath = "image_count.txt";
        const string imagesFolder  = "ExtractedImages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the folder for extracted images exists
        Directory.CreateDirectory(imagesFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            Page pageOne = doc.Pages[1];

            // Count images on the first page
            int imageCount = pageOne.Resources.Images.Count;

            // Write the count to a text file
            File.WriteAllText(outputTxtPath, imageCount.ToString());

            // Extract each image and save it as a JPEG file
            int index = 1;
            foreach (XImage img in pageOne.Resources.Images)
            {
                string imagePath = Path.Combine(imagesFolder, $"image_{index}.jpg");
                // XImage.Save expects a Stream, not a file path.
                using (FileStream fs = new FileStream(imagePath, FileMode.Create, FileAccess.Write))
                {
                    img.Save(fs, ImageFormat.Jpeg);
                }
                index++;
            }
        }

        Console.WriteLine("Image count written to " + outputTxtPath);
        Console.WriteLine("Images extracted to folder: " + imagesFolder);
    }
}
