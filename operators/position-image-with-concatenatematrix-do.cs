// Position Image with ConcatenateMatrix and Do Operators
//
// Demonstrates how to place an image at a specific location in a PDF by inserting a
// ConcatenateMatrix operator before the Do operator, then saves the document.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string imagePath = "picture.jpg";   // source image file
        const string outputPdf = "result.pdf";    // output PDF file

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document pdf = new Document())
        {
            // Add a blank page (pages are 1‑based)
            Page page = pdf.Pages.Add();

            // Load the image into the page's resource dictionary
            string imageName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Add returns the name (key) of the image in the resource dictionary
                imageName = page.Resources.Images.Add(imgStream);
            }
            // Retrieve the XImage object via the name returned above
            XImage xImage = page.Resources.Images[imageName];

            // Desired position (lower‑left corner) in user space units
            double posX = 100;   // horizontal offset
            double posY = 200;   // vertical offset

            // Desired size – use the image's intrinsic dimensions
            double imgWidth = xImage.Width;
            double imgHeight = xImage.Height;

            // Build a transformation matrix:
            // [ a b 0 ]
            // [ c d 0 ]
            // [ e f 1 ]
            // where a = width, d = height, e = posX, f = posY, b = c = 0
            double a = imgWidth;   // scale X
            double b = 0;
            double c = 0;
            double d = imgHeight;  // scale Y
            double e = posX;       // translate X
            double f = posY;       // translate Y

            // Insert the matrix operator (cm) before drawing the image
            page.Contents.Add(new ConcatenateMatrix(a, b, c, d, e, f));

            // Draw the image using the Do operator; the operand is the image's name
            page.Contents.Add(new Do(imageName));

            // Save the PDF – Document.Save(string) writes PDF regardless of extension
            pdf.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
