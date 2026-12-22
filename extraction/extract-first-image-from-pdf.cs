// Extract First Image from PDF Page and Save as JPEG
//
// Demonstrates loading a PDF with Aspose.Pdf, retrieving the first image on the first page, and
// saving it as a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf; // Core Aspose.Pdf namespace (contains Document, Page, XImage)

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJpegPath = "first_image.jpg";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least one page
            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page firstPage = pdfDoc.Pages[1];

            // Retrieve the first image from the page's image collection
            XImage firstImage = null;
            foreach (XImage img in firstPage.Resources.Images)
            {
                firstImage = img;
                break; // we only need the first image
            }

            if (firstImage == null)
            {
                Console.Error.WriteLine("No images found on the first page.");
                return;
            }

            // Save the extracted image to a JPEG file using a stream and System.Drawing.Imaging.ImageFormat
            using (FileStream fs = File.Create(outputJpegPath))
            {
                firstImage.Save(fs, ImageFormat.Jpeg);
            }

            Console.WriteLine($"First image extracted and saved to '{outputJpegPath}'.");
        }
    }
}
