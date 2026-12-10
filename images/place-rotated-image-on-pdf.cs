// Place Rotated Image on PDF Page
//
// Loads a PDF, adds an image stamp rotated by a specified angle, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // ImageStamp lives in this namespace in recent versions

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";   // source PDF
        const string outputPdf  = "output.pdf";  // result PDF
        const string imagePath  = "image.png";   // image to place
        const double angleDeg   = 45;            // rotation angle in degrees

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Create an ImageStamp for the image
            ImageStamp imgStamp = new ImageStamp(imagePath)
            {
                // Position of the stamp on the page (from the bottom‑left corner)
                XIndent = 100,
                YIndent = 500,
                // Rotate the image – the property expects degrees
                RotateAngle = angleDeg,
                // Ensure the stamp is drawn over the page content
                Background = false
            };

            // Add the stamp to the first page (pages are 1‑based)
            doc.Pages[1].AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Image placed with rotation and saved to '{outputPdf}'.");
    }
}
