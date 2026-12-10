// Retrieve First Five PDF Page Sizes
//
// Loads a PDF, reads the width and height of the first up to five pages, and writes the dimensions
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "FirstFiveSizes.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                int pageCount = doc.Pages.Count;
                int pagesToProcess = Math.Min(5, pageCount);

                // Prepare an array to hold the size information lines
                string[] sizeLines = new string[pagesToProcess];

                // Aspose.Pdf uses 1‑based page indexing
                for (int i = 1; i <= pagesToProcess; i++)
                {
                    Page page = doc.Pages[i];
                    double width = page.PageInfo.Width;   // width in points
                    double height = page.PageInfo.Height; // height in points

                    sizeLines[i - 1] = $"Page {i}: Width = {width} pt, Height = {height} pt";
                }

                // Write the collected information to a text file
                File.WriteAllLines(outputTxtPath, sizeLines);
                Console.WriteLine($"Page sizes saved to '{outputTxtPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}