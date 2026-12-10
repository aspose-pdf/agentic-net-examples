// Copy Vector Graphics from One PDF Page to Another
//
// Loads a PDF, extracts all graphics operators from page 20 and adds them to page 21, then saves
// the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 21 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 21)
            {
                Console.Error.WriteLine("The document must contain at least 21 pages.");
                return;
            }

            // Page 20 – source of graphics
            Page sourcePage = doc.Pages[20];

            // Page 21 – destination where graphics will be added
            Page targetPage = doc.Pages[21];

            // Copy all operators (including vector graphics) from the source page to the target page.
            // OperatorCollection does not have a generic AddRange that matches the source type, so we copy manually.
            foreach (var op in sourcePage.Contents)
            {
                targetPage.Contents.Add(op);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics from page 20 have been copied to page 21 and saved as '{outputPath}'.");
    }
}
