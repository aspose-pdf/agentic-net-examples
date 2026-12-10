// Delete a PDF Page and Resize Another
//
// Demonstrates how to load a PDF, delete page three, change the size of the new page four, and save
// the result as a new file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "DeleteChange.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 5 pages (so that after deleting page 3,
            // a page 4 still exists to resize)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The PDF must contain at least 5 pages.");
                return;
            }

            // Delete page 3 (Aspose.Pdf uses 1‑based indexing)
            doc.Pages.Delete(3);

            // Resize the new page 4 (originally page 5) to A4 size (595 x 842 points)
            Page pageFour = doc.Pages[4];
            pageFour.PageInfo.Width  = 595; // width in points
            pageFour.PageInfo.Height = 842; // height in points

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}