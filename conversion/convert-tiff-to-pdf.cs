// Convert TIFF Image to PDF using Aspose.Pdf
//
// Demonstrates loading a TIFF file via the Image.File property, placing it on a PDF page, and
// saving the result as a PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace (contains Document, Page, Image)

class Program
{
    static void Main()
    {
        const string tiffPath   = "input.tif";   // source TIFF image
        const string pdfPath    = "output.pdf";  // destination PDF

        // Verify the source file exists
        if (!File.Exists(tiffPath))
        {
            Console.Error.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Wrap the Document in a using block for deterministic disposal
        using (Document pdfDoc = new Document())
        {
            // Add a new page to the document
            Page page = pdfDoc.Pages.Add();

            // Create an Image object and load the TIFF via the File property
            Image img = new Image
            {
                File = tiffPath
            };

            // Optionally fit the image to the page size
            img.FixWidth = page.PageInfo.Width;
            img.FixHeight = page.PageInfo.Height;

            // Add the image to the page's paragraphs collection
            page.Paragraphs.Add(img);

            // Save the document as PDF (default format)
            pdfDoc.Save(pdfPath);
        }

        Console.WriteLine($"TIFF converted to PDF: {pdfPath}");
    }
}