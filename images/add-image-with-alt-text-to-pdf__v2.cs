// Add Image with Alt Text to PDF
//
// Demonstrates loading an existing PDF, adding a new page, embedding an image, setting alternative
// text for accessibility, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath     = "image.jpg";
        const string altText       = "Description of the embedded image";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Embed the image on the new page
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Create an Aspose.Pdf.Image and set its stream
                Aspose.Pdf.Image pdfImage = new Aspose.Pdf.Image
                {
                    ImageStream = imgStream
                };

                // Add the image to the page's content (as a paragraph)
                newPage.Paragraphs.Add(pdfImage);
            }

            // Set alternative text for all images on the new page
            foreach (XImage img in newPage.Resources.Images)
            {
                img.TrySetAlternativeText(altText, newPage);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
    }
}