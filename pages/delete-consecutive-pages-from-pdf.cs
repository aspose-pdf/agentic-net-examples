// Delete Consecutive Pages from PDF
//
// Shows how to load a PDF with Aspose.Pdf, delete pages 4‑6, and save the modified document as a
// new file.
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
        const string outputPath = "ConsecutiveDeleted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based. Delete pages 4, 5, and 6.
            // After each deletion the next page shifts to the same index (4),
            // so we delete page 4 three times.
            for (int i = 0; i < 3; i++)
            {
                doc.Pages.Delete(4);
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF without pages 4‑6 to '{outputPath}'.");
    }
}
