// Replace First Image and Add Image Stamp to PDF
//
// Loads a PDF, replaces the first embedded image with a new PNG, adds an image stamp to the first
// page, and saves the result as a new PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string sourcePdf   = "source.pdf";
        const string newImage    = "newImg0.png";
        const string stampImage  = "stamp.jpg";
        const string outputPdf   = "replaceAdd.pdf";

        // Verify source PDF exists
        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdf}");
            return;
        }

        // Load the PDF (deterministic disposal via using)
        using (Document doc = new Document(sourcePdf))
        {
            // Replace the first image (index 0) on the first page, if any
            if (doc.Pages.Count >= 1)
            {
                Page page = doc.Pages[1]; // 1‑based indexing

                if (page.Resources.Images.Count > 0)
                {
                    // Replace image at position 1 (Aspose.Pdf collections are 1‑based)
                    using (FileStream imgStream = File.OpenRead(newImage))
                    {
                        page.Resources.Images.Replace(1, imgStream);
                    }
                }
            }

            // Add an image stamp to page 1
            if (doc.Pages.Count >= 1)
            {
                Page page = doc.Pages[1];

                ImageStamp stamp = new ImageStamp(stampImage)
                {
                    Background          = false,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center
                };

                page.AddStamp(stamp);
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved as '{outputPdf}'.");
    }
}
