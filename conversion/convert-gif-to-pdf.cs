// Convert GIF Image to PDF using Aspose.Pdf
//
// Shows how to load a GIF file with Aspose.Pdf.Image, place it on a PDF page, and save the document
// as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string gifPath = "input.gif";
        const string pdfPath = "output.pdf";

        if (!File.Exists(gifPath))
        {
            Console.Error.WriteLine($"GIF file not found: {gifPath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document())
        {
            // Add a blank page (first page)
            Page page = pdfDoc.Pages.Add();

            // Load the GIF image via the Image.File property
            Image img = new Image
            {
                File = gifPath
                // You can set Width/Height here if you need to scale the image
            };

            // Add the image to the page's content
            page.Paragraphs.Add(img);

            // Save the document as PDF
            pdfDoc.Save(pdfPath);
        }

        Console.WriteLine($"GIF converted to PDF: {pdfPath}");
    }
}