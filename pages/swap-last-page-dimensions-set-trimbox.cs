// Swap Last Page Dimensions and Set TrimBox
//
// Loads a PDF, swaps the width and height of the last page, assigns a new TrimBox rectangle
// (100,100,500,700), and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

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

            // Swap the page dimensions (width ↔ height)
            double originalWidth = lastPage.PageInfo.Width;
            double originalHeight = lastPage.PageInfo.Height;
            lastPage.PageInfo.Width = originalHeight;
            lastPage.PageInfo.Height = originalWidth;

            // Assign a new TrimBox (llx, lly, urx, ury)
            lastPage.TrimBox = new Aspose.Pdf.Rectangle(100, 100, 500, 700);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}