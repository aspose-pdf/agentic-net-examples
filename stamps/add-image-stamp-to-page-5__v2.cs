// Add Image Stamp to Page 5 of PDF
//
// Demonstrates loading a PDF, creating an ImageStamp with custom position, opacity, and rotation,
// applying it to page 5, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string inputPdf  = "input.pdf";
        const string stampImg  = "stamp.png";
        const string outputPdf = "output.pdf";

        // Verify files exist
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
            // Ensure the document has at least 5 pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Get page 5 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[5];

            // Create an ImageStamp and configure its appearance
            ImageStamp imgStamp = new ImageStamp(stampImg)
            {
                XIndent      = 60,    // Horizontal offset from the left edge
                YIndent      = 70,    // Vertical offset from the bottom edge
                Opacity      = 0.55,  // Semi‑transparent
                RotateAngle  = 33     // Rotation in degrees
            };

            // Apply the stamp to the selected page
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Stamp added to page 5 and saved as '{outputPdf}'.");
    }
}