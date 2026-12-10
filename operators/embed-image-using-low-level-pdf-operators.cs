// Embed Image Using Low-Level PDF Operators
//
// Demonstrates adding an image to a PDF page by inserting it into the page resources and drawing it
// with low‑level graphics operators (GSave, ConcatenateMatrix, Do, GRestore) using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // low‑level PDF operators

class Program
{
    static void Main()
    {
        const string imagePath   = "image.jpg";
        const string outputPath  = "embedded_image.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (first page is index 1)
            Page page = doc.Pages.Add();

            // Add the image to the page resources and obtain its resource name (e.g., "Im1")
            string imageName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                imageName = page.Resources.Images.Add(imgStream);
            }

            // Build the content stream using low‑level PDF operators:
            // 1. GSave – save the graphics state
            // 2. ConcatenateMatrix – position/scale the image (scale 200×200 at (100,100))
            // 3. Do – invoke the image XObject by its resource name
            // 4. GRestore – restore the graphics state
            page.Contents.Add(new GSave());
            page.Contents.Add(new ConcatenateMatrix(200, 0, 0, 200, 100, 100));
            page.Contents.Add(new Do(imageName));
            page.Contents.Add(new GRestore());

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with embedded image saved to '{outputPath}'.");
    }
}