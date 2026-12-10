// Add Two Blank Pages with Custom Size to PDF
//
// Demonstrates loading an existing PDF, adding two blank pages, setting each page size to 400 × 600
// points, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";          // existing PDF to load
        const string outputPath = "TwoBlankSized.pdf"; // result file

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add first blank page
            Page page1 = doc.Pages.Add();
            page1.PageInfo.Width  = 400; // width in points
            page1.PageInfo.Height = 600; // height in points

            // Add second blank page
            Page page2 = doc.Pages.Add();
            page2.PageInfo.Width  = 400;
            page2.PageInfo.Height = 600;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with two blank pages to '{outputPath}'.");
    }
}