// Rotate First Page and Set BleedBox
//
// Loads a PDF, rotates the first page 90 degrees clockwise, sets its BleedBox rectangle, and saves
// the modified document.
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
            Page firstPage = doc.Pages[1];

            // Rotate the first page 90 degrees clockwise using the correct property and enum value
            firstPage.Rotate = Rotation.on90;

            // Set the BleedBox to the rectangle (llx, lly, urx, ury)
            firstPage.BleedBox = new Rectangle(50, 50, 350, 550);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated PDF to '{outputPath}'.");
    }
}
