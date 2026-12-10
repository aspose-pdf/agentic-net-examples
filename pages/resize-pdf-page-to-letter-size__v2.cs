// Resize PDF Page to Letter Size
//
// Loads a PDF, changes the dimensions of page three to 612 × 792 points (Letter size), and saves
// the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // not strictly needed but common for PDF ops

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "LetterSize.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int targetPageNumber = 3;

            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; cannot modify page {targetPageNumber}.");
                return;
            }

            // Set page size to Letter (612 x 792 points)
            Page page = doc.Pages[targetPageNumber];
            page.PageInfo.Width  = 612; // points
            page.PageInfo.Height = 792; // points

            // Alternatively, set the MediaBox explicitly:
            // page.MediaBox = new Aspose.Pdf.Rectangle(0, 0, 612, 792);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page {3} resized and saved to '{outputPath}'.");
    }
}