// Extract Third Image from PDF Page and Save as JPEG
//
// Demonstrates loading a PDF with Aspose.Pdf, locating the third image on the second page, and
// saving it as a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // For ImageFormat used by XImage.Save
using Aspose.Pdf; // Core Aspose.Pdf namespace contains Document, Page, XImage, etc.

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "extracted_image3.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 2)
                {
                    Console.Error.WriteLine("The PDF does not contain a second page.");
                    return;
                }

                Page page = doc.Pages[2]; // page 2 (1‑based)

                // Iterate over the images on the page to find the third one (index 2)
                int currentIndex = 0;
                XImage thirdImage = null;

                foreach (XImage img in page.Resources.Images)
                {
                    if (currentIndex == 2) // third image
                    {
                        thirdImage = img;
                        break;
                    }
                    currentIndex++;
                }

                if (thirdImage == null)
                {
                    Console.Error.WriteLine("The second page does not contain at least three images.");
                    return;
                }

                // Save the extracted image as JPEG. XImage.Save expects a Stream, not a file path.
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    thirdImage.Save(fs, ImageFormat.Jpeg);
                }

                Console.WriteLine($"Third image from page 2 saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
