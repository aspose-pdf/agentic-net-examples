// Apply Rotated JPEG Image Stamp to PDF Page
//
// Loads a PDF, binds a JPEG image as an ImageStamp, rotates it 90 degrees, stamps it on page 4, and
// saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string imageJpeg = "stamp.jpg";
        const string outputPdf = "output.pdf";

        // Verify that the source files exist.
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imageJpeg))
        {
            Console.Error.WriteLine($"Image file not found: {imageJpeg}");
            return;
        }

        // Load the PDF document.
        using (Document doc = new Document(inputPdf))
        {
            // Create an image stamp (core API) and bind the JPEG image.
            ImageStamp stamp = new ImageStamp(imageJpeg);

            // Rotate the stamp 90 degrees clockwise.
            stamp.RotateAngle = 90; // degrees

            // Ensure the PDF has at least 4 pages before stamping.
            if (doc.Pages.Count >= 4)
            {
                // Apply the stamp to page 4 (pages are 1‑based).
                doc.Pages[4].AddStamp(stamp);
            }
            else
            {
                Console.Error.WriteLine("The PDF does not contain a page 4 to stamp.");
            }

            // Save the resulting PDF.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
