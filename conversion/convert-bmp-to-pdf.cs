// Convert BMP Image to PDF using Aspose.Pdf
//
// Demonstrates loading a BMP file via Aspose.Pdf.Image, inserting it into a PDF page, and saving
// the document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string bmpPath = "input.bmp";
        const string pdfPath = "output.pdf";

        if (!File.Exists(bmpPath))
        {
            Console.Error.WriteLine($"BMP file not found: {bmpPath}");
            return;
        }

        // Create a new PDF document and ensure it is disposed properly
        using (Document pdfDoc = new Document())
        {
            // Add a blank page to the document
            Page page = pdfDoc.Pages.Add();

            // Load the BMP image via the Image.File property
            Image img = new Image
            {
                File = bmpPath
            };

            // Insert the image into the page's content
            page.Paragraphs.Add(img);

            // Save the document as PDF (default format)
            pdfDoc.Save(pdfPath);
        }

        Console.WriteLine($"BMP successfully converted to PDF: {pdfPath}");
    }
}