// Replace Image in PDF Document
//
// Shows how to load a PDF, locate an image on the first page by its index, replace it with a new
// bitmap, and save the updated PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";
        const string replacementImg = "replacement2.bmp";
        const string outputPdf = "replaced2.pdf";

        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePdf}");
            return;
        }

        if (!File.Exists(replacementImg))
        {
            Console.Error.WriteLine($"Replacement image not found: {replacementImg}");
            return;
        }

        // Load the PDF document
        using (var doc = new Document(sourcePdf))
        {
            const int imageIndex = 2; // Aspose.Pdf uses 1‑based indexing for images

            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The document has no pages.");
                return;
            }

            Page page = doc.Pages[1];

            // Verify that the requested image exists on the page
            if (page.Resources?.Images == null || page.Resources.Images.Count < imageIndex)
            {
                Console.Error.WriteLine($"Page does not contain an image at index {imageIndex}.");
                return;
            }

            // Replace the image using the Replace method (the indexer is read‑only)
            using (FileStream imgStream = File.OpenRead(replacementImg))
            {
                page.Resources.Images.Replace(imageIndex, imgStream);
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Image replaced and saved to '{outputPdf}'.");
    }
}
