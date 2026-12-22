// Load the PDF, extract the second image from page one and save it as a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJpegPath = "second_image.jpg";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page pageOne = pdfDoc.Pages[1];

            // Iterate over the image resources on the page to find the second image
            int imageCounter = 0;
            XImage secondImage = null;

            foreach (XImage img in pageOne.Resources.Images)
            {
                imageCounter++;
                if (imageCounter == 2)
                {
                    secondImage = img;
                    break;
                }
            }

            if (secondImage == null)
            {
                Console.Error.WriteLine("The second image was not found on page 1.");
                return;
            }

            // Save the extracted image as JPEG. XImage.Save expects a Stream, not a file path.
            using (FileStream fs = File.Create(outputJpegPath))
            {
                secondImage.Save(fs, ImageFormat.Jpeg);
            }

            Console.WriteLine($"Second image saved as JPEG to '{outputJpegPath}'.");
        }
    }
}
