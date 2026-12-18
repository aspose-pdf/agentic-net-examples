// Add Decorative Background Image to PDF Page
//
// Demonstrates how to insert a full‑page background image into the first page of a newly created
// PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for ImageStamp

class Program
{
    static void Main()
    {
        const string outputPath = "decorated.pdf";
        const string backgroundImagePath = "background.jpg";

        if (!File.Exists(backgroundImagePath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundImagePath}");
            return;
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page (page index will be 1)
            Page page = doc.Pages.Add();

            // Create an ImageStamp for the background image
            ImageStamp bgStamp = new ImageStamp(backgroundImagePath)
            {
                // Mark as background so it appears behind other content
                Background = true,
                // Scale the image to fill the entire page
                Width = page.PageInfo.Width,
                Height = page.PageInfo.Height,
                // Align to the page origin (0,0)
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Bottom,
                XIndent = 0,
                YIndent = 0
            };

            // Apply the stamp to the first page
            page.AddStamp(bgStamp);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with decorative background saved to '{outputPath}'.");
    }
}
