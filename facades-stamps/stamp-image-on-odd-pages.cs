// Stamp Image on Odd Pages of a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, creating an ImageStamp, and applying it to all odd-
// numbered pages before saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output_odd_stamped.pdf";
        const string stampImg = "stamp.png";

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

        // Load the document to get page count and to apply stamps.
        var document = new Document(inputPdf);
        int pageCount = document.Pages.Count;

        // Build an array of odd‑numbered page indexes (1‑based as Aspose.Pdf expects).
        int[] oddPages = Enumerable.Range(1, pageCount)
                                   .Where(p => p % 2 == 1)
                                   .ToArray();

        // Create an ImageStamp (core API) – it supports alignment, opacity, etc.
        var imageStamp = new ImageStamp(stampImg)
        {
            Background = false,          // place on top of existing content
            Opacity = 0.5f,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        // Apply the stamp to each odd page.
        foreach (int pageNumber in oddPages)
        {
            document.Pages[pageNumber].AddStamp(imageStamp);
        }

        // Save the modified PDF.
        document.Save(outputPdf);

        Console.WriteLine($"Odd pages stamped and saved to '{outputPdf}'.");
    }
}
