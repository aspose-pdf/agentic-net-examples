// Remove Images Inside a Rectangle from a PDF Page
//
// The example loads a PDF, scans page 3 for image objects that are completely inside a defined
// rectangle (50,50,150,150), removes those images, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // for Point

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Get page 3
            Page page = doc.Pages[3];

            // Define the rectangle area (LLX, LLY, URX, URY)
            // Use Aspose.Pdf.Rectangle for page‑geometry checks
            Aspose.Pdf.Rectangle targetRect = new Aspose.Pdf.Rectangle(50, 50, 150, 150);

            // Collect images (graphics) that lie completely inside the target rectangle
            List<Image> imagesToRemove = new List<Image>();

            foreach (var element in page.Paragraphs)
            {
                if (element is Image img)
                {
                    // Determine the image's bounding box using its margin and explicit size (FixWidth/FixHeight)
                    // If explicit size is not set (0), we cannot reliably compute the bounds, so skip such images.
                    double left = img.Margin?.Left ?? 0;
                    double bottom = img.Margin?.Bottom ?? 0;

                    double width = img.FixWidth;
                    double height = img.FixHeight;

                    if (width <= 0 || height <= 0)
                        continue; // skip images without defined size

                    double right = left + width;
                    double top = bottom + height;

                    // Check if the image rectangle is fully contained in targetRect
                    if (targetRect.Contains(new Point(left, bottom)) &&
                        targetRect.Contains(new Point(right, top)))
                    {
                        imagesToRemove.Add(img);
                    }
                }
            }

            // Remove the collected images from the page
            foreach (var img in imagesToRemove)
            {
                page.Paragraphs.Remove(img);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
