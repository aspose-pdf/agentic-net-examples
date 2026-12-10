// Get Dimensions of First Three PDF Pages
//
// Opens a PDF with Aspose.Pdf, reads the width and height of the first up to three pages, and
// writes those dimensions to a text file.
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
        const string outputPath = "FirstThreeSizes.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Open the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Write the dimensions to a text file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    // Ensure we only process up to three pages
                    int pagesToProcess = Math.Min(3, doc.Pages.Count);

                    // Pages are 1‑based in Aspose.Pdf
                    for (int i = 1; i <= pagesToProcess; i++)
                    {
                        Page page = doc.Pages[i];
                        double width = page.PageInfo.Width;   // Width in points
                        double height = page.PageInfo.Height; // Height in points

                        writer.WriteLine($"Page {i}: Width = {width} pt, Height = {height} pt");
                    }
                }
            }

            Console.WriteLine($"Page sizes written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}