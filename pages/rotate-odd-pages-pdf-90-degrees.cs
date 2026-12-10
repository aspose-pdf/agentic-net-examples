// Rotate Odd Pages in PDF by 90 Degrees
//
// Shows how to load a PDF with Aspose.Pdf, rotate every odd‑numbered page 90° using the Rotation
// enum, and save the modified document.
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
        const string outputPath = "rotated_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based; iterate from 1 to Count inclusive
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Rotate only odd‑numbered pages
                if (i % 2 == 1)
                {
                    Page page = doc.Pages[i];
                    page.Rotate = Rotation.on90;
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
    }
}