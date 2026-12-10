// Delete First Page and Resize Remaining Page in PDF
//
// Shows how to open a PDF with Aspose.Pdf, delete the first page, resize the new first page to 500
// × 700 points, and save the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Delete the first page (1‑based index)
            if (doc.Pages.Count >= 1)
                doc.Pages.Delete(1);

            // Resize the new first page to 500 × 700 points
            if (doc.Pages.Count >= 1)
                doc.Pages[1].SetPageSize(500, 700);

            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}