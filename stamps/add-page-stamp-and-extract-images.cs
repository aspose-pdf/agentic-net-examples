// Add Page Stamp to PDF and Extract Images
//
// Demonstrates loading a PDF, ensuring it has at least six pages, applying a PdfPageStamp to page 6
// with foreground rendering, saving the stamped document, and then extracting all embedded images
// to PNG files.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string stampedPdf = "stamped_output.pdf";
        const string imagesDir  = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // ---------- Load the PDF ----------
        Document doc = new Document(inputPdf);

        // Ensure the document has at least 6 pages (add blank pages if needed)
        while (doc.Pages.Count < 6)
        {
            doc.Pages.Add();
        }

        // ---------- Add a page stamp to page 6 ----------
        // Use the first page of the same document as the stamp source (any page can be used).
        PdfPageStamp pageStamp = new PdfPageStamp(inputPdf, 1)
        {
            Background = false,          // draw in foreground
            // optional positioning – here we keep default (top‑left of the page)
        };

        // Apply the stamp to page 6 (1‑based index)
        doc.Pages[6].AddStamp(pageStamp);

        // Save the stamped PDF.
        doc.Save(stampedPdf);
        Console.WriteLine($"Stamped PDF saved to '{stampedPdf}'.");

        // ---------- Extract images from the stamped PDF ----------
        Directory.CreateDirectory(imagesDir);
        Document stampedDoc = new Document(stampedPdf);
        int imageCounter = 0;

        foreach (Page page in stampedDoc.Pages)
        {
            XImageCollection images = page.Resources.Images;
            if (images == null || images.Count == 0)
                continue;

            foreach (string name in images.Names)
            {
                imageCounter++;
                string outPath = Path.Combine(imagesDir, $"image_{page.Number}_{imageCounter}_{name}.png");
                using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    images[name].Save(fs, ImageFormat.Png);
                }
                Console.WriteLine($"Extracted image to '{outPath}'.");
            }
        }

        if (imageCounter == 0)
        {
            Console.WriteLine("No images were found in the PDF.");
        }
    }
}
