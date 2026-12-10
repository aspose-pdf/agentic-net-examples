// Add Pages and Set First Page Size in PDF
//
// Demonstrates how to open an existing PDF, append two blank pages, resize the first page to 400 ×
// 400 points, and save the result using Aspose.Pdf.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add two new blank pages at the end of the document
            doc.Pages.Add(); // first added page
            doc.Pages.Add(); // second added page

            // Set the size of the first page (index 1, 1‑based) to 400x400 points
            Page firstPage = doc.Pages[1];
            firstPage.PageInfo.Width  = 400;
            firstPage.PageInfo.Height = 400;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}