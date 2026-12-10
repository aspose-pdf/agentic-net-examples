// Add Image Stamp to Page 5 of PDF
//
// Demonstrates loading a PDF, creating an ImageStamp with specific position, opacity, and rotation,
// adding it to page 5, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string stampImg  = "stamp.png";
        const string outputPdf = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImg))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImg}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Ensure the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document does not contain page 5.");
                return;
            }

            // Create the ImageStamp and configure its appearance
            ImageStamp imgStamp = new ImageStamp(stampImg)
            {
                XIndent     = 80,    // horizontal offset from the left edge
                YIndent     = 90,    // vertical offset from the bottom edge
                Opacity     = 0.3,   // 30% opacity
                RotateAngle = 15     // rotate 15 degrees clockwise
            };

            // Add the stamp to page 5
            Page page5 = doc.Pages[5];
            page5.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Stamp added and saved to '{outputPdf}'.");
    }
}