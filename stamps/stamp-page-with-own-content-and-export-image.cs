// Stamp a PDF Page with Its Own Content and Export as Image
//
// Demonstrates loading a PDF, creating a PdfPageStamp that uses page 3's own content with a custom
// height, applying the stamp, saving the PDF, and then rendering the same page to a PNG image.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string stampedPdfPath = "stamped.pdf";
        const string stampImagePath = "stamp_image.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Load the source PDF and stamp page 3 with a copy of itself.
        // ------------------------------------------------------------
        using (Document srcDoc = new Document(inputPdfPath))
        {
            if (srcDoc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF does not contain a page 3 to stamp.");
                return;
            }

            // Height of the source page that will be used as the stamp.
            double page3Height = srcDoc.Pages[3].PageInfo.Height;

            // Create a stamp that uses page 3 of the same document.
            PdfPageStamp pageStamp = new PdfPageStamp(inputPdfPath, 3)
            {
                Height = page3Height,
                Background = false // place stamp on top of existing content
            };

            // Apply the stamp to the desired page (here also page 3).
            srcDoc.Pages[3].AddStamp(pageStamp);

            // Save the stamped PDF.
            srcDoc.Save(stampedPdfPath);
            Console.WriteLine($"Stamped PDF saved to '{stampedPdfPath}'.");
        }

        // ------------------------------------------------------------
        // 2. Render the same page (page 3) to an image file.
        // ------------------------------------------------------------
        using (Document stampDoc = new Document(inputPdfPath))
        {
            if (stampDoc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF does not contain a page 3 to render as an image.");
                return;
            }

            // Concrete image device – devices are NOT IDisposable, so do NOT wrap in a using.
            var pngDevice = new PngDevice(new Resolution(300))
            {
                TransparentBackground = true
            };

            // Only the stream needs disposing.
            using (FileStream outStream = new FileStream(stampImagePath, FileMode.Create, FileAccess.Write))
            {
                pngDevice.Process(stampDoc.Pages[3], outStream);
            }

            Console.WriteLine($"Stamp image saved to '{stampImagePath}'.");
        }
    }
}
