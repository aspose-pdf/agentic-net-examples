// Rotate Page 12 and Add a Blank Page
//
// Demonstrates how to open a PDF with Aspose.Pdf, rotate the twelfth page, append a blank page, and
// save the result as a new file.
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
        const string outputPath = "RotateAdd12.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Rotate page 12 if it exists (pages are 1‑based)
            if (doc.Pages.Count >= 12)
            {
                Page page12 = doc.Pages[12];
                // Correct enum value uses the "on" prefix
                page12.Rotate = Rotation.on90; // 90 degrees clockwise
            }
            else
            {
                Console.WriteLine("Document has fewer than 12 pages; rotation skipped.");
            }

            // Add a blank page at the end of the document
            doc.Pages.Add();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated and extended PDF to '{outputPath}'.");
    }
}
