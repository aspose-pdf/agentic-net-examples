// Add Scaled Image to Page 11 of PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, scaling an image to 75 % of its original height while
// preserving aspect ratio, placing it on page 11 using a rectangle, and saving the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath = "image.jpg";

        // Verify source files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure page 11 exists (Aspose.Pdf pages are 1‑based)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document has fewer than 11 pages.");
                return;
            }

            // Get original image dimensions using System.Drawing.Image (fully qualified)
            double origWidth, origHeight;
            using (System.Drawing.Image sysImg = System.Drawing.Image.FromFile(imagePath))
            {
                origWidth = sysImg.Width;
                origHeight = sysImg.Height;
            }

            // Scale height to 75% while preserving aspect ratio
            const double scaleFactor = 0.75;
            double scaledWidth = origWidth * scaleFactor;
            double scaledHeight = origHeight * scaleFactor;

            // Define placement rectangle (lower‑left corner at (100, 500))
            double llx = 100;                     // lower‑left X
            double lly = 500;                     // lower‑left Y
            double urx = llx + scaledWidth;       // upper‑right X
            double ury = lly + scaledHeight;      // upper‑right Y
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);

            // Add the image to page 11 using the core AddImage method
            doc.Pages[11].AddImage(imagePath, rect);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image added to page 11 and saved as '{outputPdfPath}'.");
    }
}
