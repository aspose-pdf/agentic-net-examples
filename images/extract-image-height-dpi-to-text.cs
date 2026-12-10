// Extract Image Height and DPI from PDF and Write to Text
//
// The example opens a PDF with Aspose.Pdf, iterates over each page's images, reads each image's
// height and vertical resolution (DPI), multiplies them, and saves the results to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using System.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "image_dimensions.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the Document is disposed deterministically
        using (Document doc = new Document(inputPdf))
        {
            var lines = new List<string>();

            // Pages are 1‑based in Aspose.Pdf
            for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber++)
            {
                Page page = doc.Pages[pageNumber];
                int imageIndex = 0;

                // Iterate over the images on the page
                foreach (XImage img in page.Resources.Images)
                {
                    imageIndex++;

                    // XImage does not expose resolution directly. Extract the image bytes
                    // into a System.Drawing.Image to read its DPI (vertical resolution).
                    double resolutionY;
                    using (var ms = new MemoryStream())
                    {
                        img.Save(ms); // Save the XImage to a stream
                        ms.Position = 0;
                        using (System.Drawing.Image sysImg = System.Drawing.Image.FromStream(ms))
                        {
                            resolutionY = sysImg.VerticalResolution; // DPI (dots per inch)
                        }
                    }

                    // Height (points) multiplied by vertical resolution (dots per inch)
                    double product = img.Height * resolutionY;

                    string line = $"Page {pageNumber}, Image {imageIndex}: Height={img.Height}, ResolutionY={resolutionY}, Product={product}";
                    lines.Add(line);
                }
            }

            // Write the collected information to a text file
            File.WriteAllLines(outputTxt, lines);
            Console.WriteLine($"Image data written to '{outputTxt}'.");
        }
    }
}
