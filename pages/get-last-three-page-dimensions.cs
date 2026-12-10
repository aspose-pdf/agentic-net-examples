// Get Dimensions of the Last Three PDF Pages
//
// Opens a PDF file, extracts the width and height of the final three pages, and writes the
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "LastThreeSizes.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            int pageCount = doc.Pages.Count;

            // Ensure there are at least three pages
            if (pageCount < 3)
            {
                Console.Error.WriteLine("The document has fewer than three pages.");
                return;
            }

            // Determine the page numbers of the last three pages (1‑based indexing)
            int startPage = pageCount - 2; // e.g., if count=10, startPage=8

            // Write dimensions to the output text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                for (int i = startPage; i <= pageCount; i++)
                {
                    // Access pages using 1‑based index as required by Aspose.Pdf
                    Page page = doc.Pages[i];

                    // Page dimensions are in points (1 point = 1/72 inch)
                    double width = page.PageInfo.Width;
                    double height = page.PageInfo.Height;

                    writer.WriteLine($"Page {i}: Width = {width} pt, Height = {height} pt");
                }
            }

            Console.WriteLine($"Dimensions of the last three pages written to '{outputTxtPath}'.");
        }
    }
}