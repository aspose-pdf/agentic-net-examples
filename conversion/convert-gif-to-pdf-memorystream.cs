// Convert GIF Image to PDF from MemoryStream
//
// Demonstrates loading a GIF image from a MemoryStream and embedding it into a PDF page using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // not required here but kept for completeness

class Program
{
    static void Main()
    {
        // Path to the GIF file (could be any source, here we read it into a byte array)
        const string gifPath = "image.gif";
        const string pdfPath = "output.pdf";

        if (!File.Exists(gifPath))
        {
            Console.Error.WriteLine($"GIF file not found: {gifPath}");
            return;
        }

        // Read GIF bytes (simulating any source that provides a MemoryStream)
        byte[] gifBytes = File.ReadAllBytes(gifPath);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document())
        {
            // Add a new page to the document
            Page page = pdfDoc.Pages.Add();

            // Load the GIF image from a MemoryStream and add it to the page
            using (MemoryStream ms = new MemoryStream(gifBytes))
            {
                // Create an Image object and assign the stream
                Image img = new Image
                {
                    ImageStream = ms
                };

                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(img);
            }

            // Save the PDF to disk
            pdfDoc.Save(pdfPath);
        }

        Console.WriteLine($"GIF has been converted to PDF: {pdfPath}");
    }
}