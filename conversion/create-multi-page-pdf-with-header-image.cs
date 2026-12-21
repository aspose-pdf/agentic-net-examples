// Create Multi-Page PDF with Header Image
//
// Demonstrates how to generate a PDF with three pages, add a header image to the first page, and
// save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "header.jpg";
        const string outputPath = "multiPageHeader.pdf";

        // Verify the image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add three blank pages (pages are 1‑based)
            Page page1 = doc.Pages.Add();
            doc.Pages.Add(); // page2
            doc.Pages.Add(); // page3

            // Insert the header image on the first page
            // The Image class can load the file directly via the File property.
            // Use FixWidth (or FixHeight) to control the displayed size.
            Image headerImage = new Image
            {
                File = imagePath,
                FixWidth = 500 // width in points; height scales proportionally
            };

            // Add the image to the page's content stream
            page1.Paragraphs.Add(headerImage);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}
