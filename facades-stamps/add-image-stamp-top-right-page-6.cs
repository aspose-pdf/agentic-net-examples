// Add Image Stamp to Top‑Right Corner of Page 6
//
// Loads a PDF, obtains the size of page 6, places an image stamp aligned to the top‑right corner of
// that page, and saves the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "stamped_output.pdf";
        const string stampImg = "stamp.png";

        // Verify files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImg))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImg}");
            return;
        }

        // Load the PDF document (core API)
        Document doc = new Document(inputPdf);

        // Ensure the document has at least 6 pages
        if (doc.Pages.Count < 6)
        {
            Console.Error.WriteLine("The PDF does not contain page 6.");
            return;
        }

        // Obtain page size of page 6 using the core Page.Rect property
        var pageRect = doc.Pages[6].Rect;
        Console.WriteLine($"Page 6 size: Width={pageRect.Width}, Height={pageRect.Height}");

        // Create an image stamp and align it to the top‑right corner of the page
        ImageStamp stamp = new ImageStamp(stampImg)
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment   = VerticalAlignment.Top,
            Background = false // make stamp transparent over existing content
        };

        // Apply the stamp to page 6 using the core stamping API
        doc.Pages[6].AddStamp(stamp);

        // Save the modified PDF
        doc.Save(outputPdf);
        Console.WriteLine($"Stamp applied to page 6 and saved as '{outputPdf}'.");
    }
}
