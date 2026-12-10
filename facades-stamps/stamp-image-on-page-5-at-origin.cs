// Add Image Stamp to Page 5 at (0,0)
//
// Loads a PDF, retrieves the size of page 5, places an image stamp with its origin at the
// lower‑left corner (0,0) of that page, and saves the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.Drawing;               // SizeF
using System.IO;
using Aspose.Pdf;               // Document, Page, ImageStamp

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string stampImg  = "stamp.png";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        if (!File.Exists(stampImg))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImg}");
            return;
        }

        // Load the PDF document (Aspose.Pdf core API)
        Document doc = new Document(inputPdf);

        // Ensure the document has at least 5 pages
        if (doc.Pages.Count < 5)
        {
            Console.Error.WriteLine("The PDF does not contain a page 5.");
            return;
        }

        // Retrieve size of page 5 (pages are 1‑based)
        Page page5 = doc.Pages[5];
        SizeF page5Size = new SizeF((float)page5.PageInfo.Width, (float)page5.PageInfo.Height);
        Console.WriteLine($"Page 5 size: Width={page5Size.Width}, Height={page5Size.Height}");

        // Create an image stamp and place its origin at (0,0) – lower‑left corner of the page
        ImageStamp stamp = new ImageStamp(stampImg)
        {
            // (0,0) in Aspose.Pdf coordinates is the lower‑left corner of the page
            XIndent = 0,
            YIndent = 0,
            // Optional: keep original image size or scale as needed
            // Width = page5Size.Width,
            // Height = page5Size.Height
        };

        // Apply the stamp to page 5
        page5.AddStamp(stamp);

        // Save the modified PDF
        doc.Save(outputPdf);

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
