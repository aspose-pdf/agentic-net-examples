// Add Image with Fixed Width to PDF Page
//
// Demonstrates loading a PDF, inserting a JPEG image onto page 2, setting its width to 180 points,
// and saving the result as a new PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePdfPath = "source.pdf";
        const string imagePath     = "photo.jpg";
        const string outputPdfPath = "photoWidth180.pdf";

        // Ensure source PDF exists
        if (!File.Exists(sourcePdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdfPath}");
            return;
        }

        // Ensure image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(sourcePdfPath))
        {
            // Page indices are 1‑based; get page 2
            Page page = doc.Pages[2];

            // Open the image file stream; keep it open until the document is saved
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Create an Image object and set its width to 180 points
                Image img = new Image
                {
                    ImageStream = imgStream,
                    FixWidth    = 180 // points
                };

                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(img);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image added and saved to '{outputPdfPath}'.");
    }
}