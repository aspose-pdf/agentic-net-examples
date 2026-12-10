// Extract Page 5 Dimensions from PDF
//
// Loads a PDF, verifies it contains at least five pages, retrieves the width and height of page
// five, and writes those dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "SizeInfo.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Verify that the document contains at least five pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Aspose.Pdf uses 1‑based page indexing
            Page page5 = doc.Pages[5];

            // Page dimensions are accessed via the PageInfo object
            double width = page5.PageInfo.Width;
            double height = page5.PageInfo.Height;

            string result = $"Width: {width}{Environment.NewLine}Height: {height}";
            File.WriteAllText(outputPath, result);
        }

        Console.WriteLine($"Page 5 dimensions saved to '{outputPath}'.");
    }
}
