// Convert JPG Image to PDF
//
// Shows how to load a JPEG file into an Aspose.Pdf.Image, place it on a PDF page, and save the
// result as a PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string jpegPath = "image.jpg";
        const string pdfPath = "output.pdf";

        if (!File.Exists(jpegPath))
        {
            Console.Error.WriteLine($"Image file not found: {jpegPath}");
            return;
        }

        // Create a new PDF document and ensure it is disposed properly
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create an Image object and set its source file
            Aspose.Pdf.Image img = new Aspose.Pdf.Image
            {
                File = jpegPath
            };

            // Add the image to the page
            page.Paragraphs.Add(img);

            // Save the document as PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"JPG converted to PDF: {pdfPath}");
    }
}