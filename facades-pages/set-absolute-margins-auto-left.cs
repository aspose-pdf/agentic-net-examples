// Set Absolute Margins with Auto Left Margin
//
// Demonstrates how to load a PDF, keep the left margin automatic, and apply fixed 10‑point margins
// to the right, top, and bottom of every page, then save the result.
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
        const string outputPath = "output11.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using Aspose.Pdf.Document (PdfFileEditor does not support SetPageMargins)
        Document pdfDoc = new Document(inputPath);

        // Apply absolute margins: left = keep original (Auto), right = 10 pt, top = 10 pt, bottom = 10 pt
        foreach (Page page in pdfDoc.Pages)
        {
            // Ensure a MarginInfo instance exists
            if (page.PageInfo.Margin == null)
                page.PageInfo.Margin = new MarginInfo();

            // Right, Top, Bottom margins set to 10 points; Left left unchanged (Auto)
            page.PageInfo.Margin.Right = 10;
            page.PageInfo.Margin.Top = 10;
            page.PageInfo.Margin.Bottom = 10;
        }

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Margins applied and saved to {outputPath}");
    }
}
