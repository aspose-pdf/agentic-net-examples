// Load A Pdf Rotate The Last Page By 90 Degrees And Save As Rotatedlast.Pdf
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
        const string outputPath = "RotatedLast.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count > 0)
            {
                // Aspose.Pdf uses 1‑based indexing for pages
                int lastPageNumber = doc.Pages.Count;
                Page lastPage = doc.Pages[lastPageNumber];

                // Rotate the last page 90 degrees clockwise
                lastPage.Rotate = Rotation.on90;
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
    }
}
