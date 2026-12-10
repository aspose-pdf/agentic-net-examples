// Get PDF Page Dimensions and Write to Text File
//
// Loads a PDF with Aspose.Pdf, reads the width and height of each page, and writes the dimensions
// to a text file.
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
        const string outputPath = "PagesSizes.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Open the output text file for writing
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];
                    // Retrieve page dimensions (points)
                    double width = page.PageInfo.Width;
                    double height = page.PageInfo.Height;

                    // Write size information to the text file
                    writer.WriteLine($"Page {i}: Width = {width} pt, Height = {height} pt");
                }
            }
        }

        Console.WriteLine($"Page sizes written to '{outputPath}'.");
    }
}