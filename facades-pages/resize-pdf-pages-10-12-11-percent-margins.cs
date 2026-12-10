// Resize PDF Pages 10-12 with 11% Margins
//
// Demonstrates loading a PDF, calculating 11% margins based on a reference page, applying those
// margins to pages 10‑12, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // kept for potential future Facades usage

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

        // Load the document to work with pages and their dimensions.
        Document pdfDoc = new Document(inputPath);

        // Ensure the source has at least 12 pages.
        if (pdfDoc.Pages.Count < 12)
        {
            Console.Error.WriteLine("The PDF does not contain pages 10‑12.");
            return;
        }

        // Calculate 11% margins based on the size of page 10 (assumes pages 10‑12 have the same size).
        Page referencePage = pdfDoc.Pages[10];
        double leftMargin   = referencePage.PageInfo.Width  * 0.11; // 11% of width
        double rightMargin  = leftMargin;
        double topMargin    = referencePage.PageInfo.Height * 0.11; // 11% of height
        double bottomMargin = topMargin;

        // Apply the margins to pages 10, 11 and 12.
        int[] pagesToResize = new int[] { 10, 11, 12 };
        foreach (int pageNumber in pagesToResize)
        {
            Page page = pdfDoc.Pages[pageNumber];
            page.PageInfo.Margin = new MarginInfo(leftMargin, rightMargin, topMargin, bottomMargin);
        }

        // Save the updated PDF.
        pdfDoc.Save(outputPath);
        Console.WriteLine($"Pages 10‑12 resized with 11% margins and saved to '{outputPath}'.");
    }
}
