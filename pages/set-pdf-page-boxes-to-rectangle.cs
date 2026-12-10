// Set PDF Page Boxes to a Fixed Rectangle
//
// Loads a PDF, sets the CropBox, BleedBox, TrimBox, and ArtBox of every page to the rectangle
// (0,0,400,600), and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define the rectangle to be applied to all box properties
            Aspose.Pdf.Rectangle targetRect = new Aspose.Pdf.Rectangle(0, 0, 400, 600);

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Set the various page boxes
                page.CropBox   = targetRect;
                page.BleedBox  = targetRect;
                page.TrimBox   = targetRect;
                page.ArtBox    = targetRect;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated boxes to '{outputPath}'.");
    }
}