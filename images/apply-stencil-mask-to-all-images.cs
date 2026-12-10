// Apply Stencil Mask to All Images in a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through each page and image, applying a
// grayscale stencil mask to every image, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string maskImagePath = "mask.png"; // stencil mask image (grayscale)

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(maskImagePath))
        {
            Console.Error.WriteLine($"Mask image not found: {maskImagePath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement).
            for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
            {
                Page page = pdfDoc.Pages[pageIndex];

                // Apply the stencil mask to every image on the current page.
                foreach (XImage img in page.Resources.Images)
                {
                    // AddStencilMask expects a Stream containing the mask image.
                    using (FileStream maskStream = File.OpenRead(maskImagePath))
                    {
                        img.AddStencilMask(maskStream);
                    }
                }
            }

            // Save the modified PDF.
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with stencil masks applied: {outputPdfPath}");
    }
}
