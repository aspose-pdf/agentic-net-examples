// Get Dimensions of PDF Pages 9 and 10
//
// Opens a PDF with Aspose.Pdf, reads the width and height of pages 9 and 10, and writes the
// measurements to a text file.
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
        const string outputPath = "Pages9and10.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 10 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The PDF contains fewer than 10 pages.");
                return;
            }

            // Retrieve pages 9 and 10
            Page page9 = doc.Pages[9];
            Page page10 = doc.Pages[10];

            // Get dimensions in points (1 point = 1/72 inch)
            double width9 = page9.PageInfo.Width;
            double height9 = page9.PageInfo.Height;
            double width10 = page10.PageInfo.Width;
            double height10 = page10.PageInfo.Height;

            // Write dimensions to a text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Page 9: Width = {width9} pt, Height = {height9} pt");
                writer.WriteLine($"Page 10: Width = {width10} pt, Height = {height10} pt");
            }
        }

        Console.WriteLine($"Page dimensions have been written to '{outputPath}'.");
    }
}