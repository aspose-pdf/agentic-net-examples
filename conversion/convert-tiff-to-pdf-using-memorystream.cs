// Convert TIFF Image to PDF from MemoryStream
//
// Demonstrates loading a TIFF image into a MemoryStream and embedding it into a PDF page using
// Aspose.Pdf, then saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string tiffPath = "image.tif";
        const string pdfPath = "output.pdf";

        if (!File.Exists(tiffPath))
        {
            Console.Error.WriteLine($"TIFF file not found: {tiffPath}");
            return;
        }

        // Load the TIFF image into a byte array (simulating any source that provides a MemoryStream)
        byte[] tiffBytes = File.ReadAllBytes(tiffPath);

        // Create the PDF document and add the image from the MemoryStream
        using (MemoryStream imgStream = new MemoryStream(tiffBytes))
        using (Document pdfDoc = new Document())
        {
            // Add a new page to the document
            Page page = pdfDoc.Pages.Add();

            // Create a paragraph‑level Image and feed the stream.
            // The Image class has a parameter‑less constructor; the image data is supplied via ImageStream.
            Image pdfImage = new Image
            {
                ImageStream = imgStream,
                // Optional: scale the image to fill the page (or set any desired size)
                FixWidth = page.PageInfo.Width,
                FixHeight = page.PageInfo.Height
            };
            page.Paragraphs.Add(pdfImage);

            // Save the PDF
            pdfDoc.Save(pdfPath);
        }

        Console.WriteLine($"TIFF successfully converted to PDF: {pdfPath}");
    }
}
