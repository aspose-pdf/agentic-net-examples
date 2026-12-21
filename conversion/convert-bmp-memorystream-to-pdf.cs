// Convert BMP Image Stream to PDF
//
// Shows how to load a BMP file into a MemoryStream, assign it to an Aspose.Pdf Image via the
// ImageStream property, add the image to a PDF page, and save the document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string bmpPath   = "image.bmp";
        const string outputPdf = "output.pdf";

        if (!File.Exists(bmpPath))
        {
            Console.Error.WriteLine($"BMP file not found: {bmpPath}");
            return;
        }

        // Load BMP data into a MemoryStream
        using (FileStream fileStream = File.OpenRead(bmpPath))
        using (MemoryStream memoryStream = new MemoryStream())
        {
            fileStream.CopyTo(memoryStream);
            memoryStream.Position = 0; // reset to beginning

            // Create a new PDF document
            using (Document pdfDoc = new Document())
            {
                // Add a page to the document
                Page page = pdfDoc.Pages.Add();

                // Create an Image object and assign the MemoryStream
                Image img = new Image
                {
                    ImageStream = memoryStream
                };

                // Insert the image into the page
                page.Paragraphs.Add(img);

                // Save the document as PDF
                pdfDoc.Save(outputPdf);
            }
        }

        Console.WriteLine($"PDF created successfully: {outputPdf}");
    }
}