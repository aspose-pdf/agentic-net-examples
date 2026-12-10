// Read PDF Page Dimensions with Aspose.Pdf
//
// Loads a PDF file, iterates through each page, and logs the page width and height (in points) to
// the console.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Width and Height are available via PageInfo (measured in points)
                double width  = page.PageInfo.Width;
                double height = page.PageInfo.Height;

                Console.WriteLine($"Page {i}: Width = {width}, Height = {height}");
            }
        }
    }
}