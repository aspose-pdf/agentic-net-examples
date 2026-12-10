// Resize a PDF Page and Delete Another Page
//
// Demonstrates loading a PDF with Aspose.Pdf, changing the dimensions of page three, removing page
// five, and saving the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            // Change size of page 3 to 400 x 600 points
            Page pageThree = doc.Pages[3];
            pageThree.PageInfo.Width  = 400;
            pageThree.PageInfo.Height = 600;

            // Delete page 5 (if it exists)
            if (doc.Pages.Count >= 5)
                doc.Pages.Delete(5);

            // Save the modified document (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}