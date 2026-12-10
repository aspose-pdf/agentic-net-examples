// Resize Specific PDF Pages to Letter Size
//
// Demonstrates loading a PDF with Aspose.Pdf, changing the dimensions of selected pages (7‑9) to
// Letter size, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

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

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Define Letter page size in points (1 point = 1/72 inch).
        const double letterWidth = 612;  // 8.5 * 72
        const double letterHeight = 792; // 11 * 72

        // Apply the size to pages 7, 8 and 9 (1‑based indexing).
        for (int pageNumber = 7; pageNumber <= 9 && pageNumber <= doc.Pages.Count; pageNumber++)
        {
            Page page = doc.Pages[pageNumber];
            page.PageInfo.Width = letterWidth;
            page.PageInfo.Height = letterHeight;
            page.PageInfo.IsLandscape = false; // ensure portrait orientation
        }

        // Save the modified PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
