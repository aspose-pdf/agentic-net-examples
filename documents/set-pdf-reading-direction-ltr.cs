// Set PDF Reading Direction to Left-to-Right
//
// Demonstrates loading a PDF with Aspose.Pdf, changing its reading direction to left‑to‑right, and
// saving the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "LeftToRightDirection.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, set reading direction to Left-to-Right, and save.
        using (Document doc = new Document(inputPath))
        {
            // Set the document direction. The Direction enum uses L2R for left‑to‑right.
            doc.Direction = Direction.L2R;

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}
