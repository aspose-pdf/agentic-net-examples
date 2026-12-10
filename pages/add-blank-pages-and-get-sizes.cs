// Add Blank Pages and Retrieve Their Sizes
//
// Loads a PDF, appends three blank pages, writes the width and height of each new page to a text
// file, and saves the updated PDF.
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
        const string outputPdf = "output.pdf";
        const string sizesPath = "AddedPagesSizes.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three blank pages to the end of the document
            for (int i = 0; i < 3; i++)
            {
                doc.Pages.Add();
            }

            // Retrieve dimensions of the newly added pages
            // Aspose.Pdf uses 1‑based page indexing (see global rule)
            int totalPages = doc.Pages.Count; // total after adding
            int firstNewPage = totalPages - 2; // index of the first added page

            using (StreamWriter writer = new StreamWriter(sizesPath, false))
            {
                for (int i = firstNewPage; i <= totalPages; i++)
                {
                    Page page = doc.Pages[i];
                    double width = page.PageInfo.Width;   // width in points
                    double height = page.PageInfo.Height; // height in points
                    writer.WriteLine($"Page {i}: Width = {width} pt, Height = {height} pt");
                }
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Added pages saved to '{outputPdf}'. Sizes written to '{sizesPath}'.");
    }
}