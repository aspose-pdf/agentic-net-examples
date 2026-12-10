// Swap Page Dimensions by Modifying MediaBox
//
// Shows how to load a PDF, exchange the width and height of the first page by creating a new
// MediaBox rectangle, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_swapped.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page firstPage = doc.Pages[1];

            // Retrieve the current MediaBox rectangle
            Aspose.Pdf.Rectangle mediaBox = firstPage.MediaBox;

            // Calculate current width and height
            double llx = mediaBox.LLX;
            double lly = mediaBox.LLY;
            double urx = mediaBox.URX;
            double ury = mediaBox.URY;
            double width  = urx - llx;
            double height = ury - lly;

            // Create a new rectangle with swapped dimensions (width ↔ height)
            Aspose.Pdf.Rectangle swappedBox = new Aspose.Pdf.Rectangle(
                llx,                // lower‑left X stays the same
                lly,                // lower‑left Y stays the same
                llx + height,       // new upper‑right X = original height
                lly + width         // new upper‑right Y = original width
            );

            // Apply the swapped MediaBox to the page
            firstPage.MediaBox = swappedBox;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with swapped page dimensions to '{outputPath}'.");
    }
}