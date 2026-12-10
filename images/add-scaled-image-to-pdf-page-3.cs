// Add Scaled Image to PDF Page 3
//
// Shows how to load a PDF with Aspose.Pdf, scale an image, place it on the third page using
// AddImage, and save the modified document.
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
        const string imagePath = "image.jpg";
        const string outputPdfPath = "output.pdf";

        // Verify required files exist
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

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Ensure the document has at least three pages (Aspose.Pdf uses 1‑based indexing)
                if (pdfDoc.Pages.Count < 3)
                {
                    Console.Error.WriteLine("The PDF does not contain a third page.");
                    return;
                }

                // Load the image to obtain its original dimensions (System.Drawing.Image)
                using (System.Drawing.Image sysImg = System.Drawing.Image.FromFile(imagePath))
                {
                    const double scaleFactor = 0.5; // 50 % of original size
                    double scaledWidth = sysImg.Width * scaleFactor;
                    double scaledHeight = sysImg.Height * scaleFactor;

                    // Define the rectangle where the image will be placed on page 3
                    // Aspose.Pdf.Rectangle expects (left, bottom, right, top)
                    var rect = new Aspose.Pdf.Rectangle(0, 0, scaledWidth, scaledHeight);

                    // Retrieve page three (1‑based index) and add the image using the rectangle
                    Page pageThree = pdfDoc.Pages[3];
                    pageThree.AddImage(imagePath, rect);
                }

                // Save the modified PDF
                pdfDoc.Save(outputPdfPath);
            }

            Console.WriteLine($"Image added to page 3 and saved as '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
