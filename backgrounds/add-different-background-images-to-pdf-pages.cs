// Add Background Images to PDF Pages
//
// Shows how to load image streams, create ImageStamp objects as background artifacts, assign each
// to a different PDF page, and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // ImageStamp resides here

class Program
{
    static void Main()
    {
        // Paths to the image files (replace with actual paths or streams as needed)
        const string imagePath1 = "image1.jpg";
        const string imagePath2 = "image2.jpg";
        const string outputPdfPath = "output.pdf";

        // Verify that image files exist
        if (!File.Exists(imagePath1) || !File.Exists(imagePath2))
        {
            Console.Error.WriteLine("One or both image files were not found.");
            return;
        }

        // Create a new PDF document
        using (Document pdfDoc = new Document())
        {
            // Add two blank pages (pages are 1‑based)
            pdfDoc.Pages.Add(); // Page 1
            pdfDoc.Pages.Add(); // Page 2

            // ----- Page 1 background image -----
            using (FileStream imgStream1 = File.OpenRead(imagePath1))
            {
                ImageStamp stamp1 = new ImageStamp(imgStream1)
                {
                    XIndent = 0,
                    YIndent = 0,
                    // Set the stamp to be drawn behind page content
                    Background = true,
                    Opacity = 1.0
                };
                pdfDoc.Pages[1].AddStamp(stamp1);
            }

            // ----- Page 2 background image -----
            using (FileStream imgStream2 = File.OpenRead(imagePath2))
            {
                ImageStamp stamp2 = new ImageStamp(imgStream2)
                {
                    XIndent = 0,
                    YIndent = 0,
                    Background = true,
                    Opacity = 1.0
                };
                pdfDoc.Pages[2].AddStamp(stamp2);
            }

            // Save the PDF (no SaveOptions needed for PDF output)
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
    }
}
