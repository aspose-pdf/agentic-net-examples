// Swap Page Dimensions in PDF
//
// Loads a PDF, iterates through each page, swaps the width and height by reassigning the MediaBox
// rectangle, and saves the modified document.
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
        const string outputPath = "rotated_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdf = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= pdf.Pages.Count; i++)
            {
                Page page = pdf.Pages[i];

                // Retrieve current MediaBox dimensions
                Aspose.Pdf.Rectangle mb = page.MediaBox;
                double llx = mb.LLX;
                double lly = mb.LLY;
                double urx = mb.URX;
                double ury = mb.URY;

                double width  = urx - llx;
                double height = ury - lly;

                // Swap width and height by creating a new MediaBox rectangle
                page.MediaBox = new Aspose.Pdf.Rectangle(
                    llx,                // lower‑left X stays the same
                    lly,                // lower‑left Y stays the same
                    llx + height,       // new upper‑right X = original height
                    lly + width);       // new upper‑right Y = original width
            }

            // Save the modified PDF (still inside the using block)
            pdf.Save(outputPath);
        }

        Console.WriteLine($"Pages dimensions swapped and saved to '{outputPath}'.");
    }
}