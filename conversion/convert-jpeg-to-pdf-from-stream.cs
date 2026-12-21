// Convert JPG Image to PDF Using Stream
//
// Demonstrates loading a JPG file from a FileStream, embedding it as an Image object on a new PDF
// page, and saving the result as a PDF document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string jpgPath   = "image.jpg";   // source JPG file
        const string pdfPath   = "output.pdf";  // destination PDF file

        if (!File.Exists(jpgPath))
        {
            Console.Error.WriteLine($"File not found: {jpgPath}");
            return;
        }

        // Load the JPG image from a stream and embed it into a new PDF document
        using (FileStream imgStream = File.OpenRead(jpgPath))
        using (Document pdfDoc = new Document())
        {
            // Add a new page to the PDF
            Page page = pdfDoc.Pages.Add();

            // Create an Image object and assign the stream
            Image pdfImage = new Image
            {
                ImageStream = imgStream
            };

            // Add the image to the page's content
            page.Paragraphs.Add(pdfImage);

            // Save the resulting PDF
            pdfDoc.Save(pdfPath);
        }

        Console.WriteLine($"JPG converted to PDF: {pdfPath}");
    }
}