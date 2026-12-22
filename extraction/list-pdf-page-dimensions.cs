// List PDF Page Dimensions
//
// The example opens a PDF file with Aspose.Pdf, iterates through each page, and prints the page
// index together with its width and height as a plain‑text table.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Header for the plain‑text table
            Console.WriteLine("Page\tWidth\tHeight");

            // Aspose.Pdf uses 1‑based page indexing (see page-indexing-one-based rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                double width = page.PageInfo.Width;
                double height = page.PageInfo.Height;

                // Output a row: page index, width, height
                Console.WriteLine($"{i}\t{width}\t{height}");
            }
        }
    }
}