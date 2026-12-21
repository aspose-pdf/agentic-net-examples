// Create PDF with Fixed-Width Image
//
// Demonstrates how to create a PDF, add a page, set an image's FixWidth before assigning its source
// stream, place the image on the page, and save the document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "widthBeforeFile.pdf";

        // A minimal 1x1 PNG (transparent) encoded in Base64.
        const string base64Png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=";

        // Create a new PDF document.
        using (var doc = new Document())
        {
            // Add a page.
            Page page = doc.Pages.Add();

            // Create an Image, set FixWidth before assigning the source.
            Image img = new Image();
            img.FixWidth = 200; // width in points
            img.ImageStream = new MemoryStream(Convert.FromBase64String(base64Png));

            // Add the image to the page.
            page.Paragraphs.Add(img);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
