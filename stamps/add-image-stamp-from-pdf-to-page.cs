// Add Image Stamp from External PDF to a Specific Page
//
// Demonstrates loading a PDF, rendering a page from another PDF as an image, creating an ImageStamp
// with a custom height, and applying it to page 6 of the target document.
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
        // Paths for the target PDF, the external PDF used as a stamp, and the output file
        const string targetPdfPath = "target.pdf";
        const string stampPdfPath  = "stamp.pdf";
        const string outputPdfPath = "output.pdf";

        // Verify that the input files exist
        if (!File.Exists(targetPdfPath) || !File.Exists(stampPdfPath))
        {
            Console.Error.WriteLine("One or more input files were not found.");
            return;
        }

        // Load the target PDF (the document to be modified)
        using (Document targetDoc = new Document(targetPdfPath))
        {
            // Load the external PDF that provides the stamp content
            using (Document stampDoc = new Document(stampPdfPath))
            {
                // Ensure the target PDF has at least 6 pages (Aspose.Pdf uses 1‑based indexing)
                if (targetDoc.Pages.Count < 6)
                {
                    Console.Error.WriteLine("The target PDF contains fewer than 6 pages.");
                    return;
                }

                // Convert the first page of the stamp PDF to an image in memory
                using (var imageStream = new MemoryStream())
                {
                    // Render the page at a reasonable resolution (e.g., 150 DPI)
                    var resolution = new Resolution(150);
                    var pngDevice = new PngDevice(resolution);
                    pngDevice.Process(stampDoc.Pages[1], imageStream);
                    imageStream.Position = 0; // rewind for reading

                    // Create an ImageStamp from the rendered image
                    var imageStamp = new ImageStamp(imageStream)
                    {
                        // Set the desired height (width will be scaled proportionally)
                        Height = 100,
                        // Optional: position the stamp (default is bottom‑left corner)
                        // SetOrigin(x, y) can be used if a specific location is required
                    };

                    // Add the stamp to page 6 of the target PDF
                    targetDoc.Pages[6].AddStamp(imageStamp);
                }
            }

            // Save the modified PDF
            targetDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
