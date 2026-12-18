// Set Page Background Image in PDF
//
// Shows how to load an image stream, assign it as the BackgroundImage of a PDF page, and save the
// resulting document using Aspose.PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string imagePath = "background.jpg";
        const string outputPdf = "output.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Open the image stream once and keep it alive until the document is saved
        using (FileStream imgStream = File.OpenRead(imagePath))
        using (Document doc = new Document())
        {
            // Add a single page to the document
            Page page = doc.Pages.Add();

            // Create the Image object using the parameter‑less constructor and assign the stream
            Image bgImage = new Image
            {
                ImageStream = imgStream,
                // Optionally stretch the image to fill the whole page
                FixWidth = page.PageInfo.Width,
                FixHeight = page.PageInfo.Height
            };

            // Set the loaded image as the page background
            page.BackgroundImage = bgImage;

            // Save the PDF to the specified path
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
