// Swap Width and Height of Last PDF Page
//
// Loads a PDF, swaps the width and height of the last page by exchanging the MediaBox dimensions,
// and saves the result.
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
            int lastPageIndex = doc.Pages.Count;
            Page lastPage = doc.Pages[lastPageIndex];

            // Get current MediaBox rectangle (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle mediaBox = lastPage.MediaBox;

            // Calculate current width and height
            double width  = mediaBox.URX - mediaBox.LLX;
            double height = mediaBox.URY - mediaBox.LLY;

            // Swap width and height while keeping lower‑left corner unchanged
            Aspose.Pdf.Rectangle swapped = new Aspose.Pdf.Rectangle(
                mediaBox.LLX,               // same lower‑left X
                mediaBox.LLY,               // same lower‑left Y
                mediaBox.LLX + height,      // new upper‑right X = llx + original height
                mediaBox.LLY + width);      // new upper‑right Y = lly + original width

            // Apply the swapped rectangle to the page
            lastPage.MediaBox = swapped;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with swapped dimensions to '{outputPath}'.");
    }
}