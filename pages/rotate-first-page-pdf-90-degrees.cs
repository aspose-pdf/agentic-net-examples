// Rotate First Page of PDF by 90 Degrees
//
// Shows how to load a PDF with Aspose.Pdf, rotate the first page 90° clockwise, and save the
// modified document.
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
        const string outputPath = "rotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; get the first page
            Page firstPage = doc.Pages[1];

            // Rotate the page 90 degrees clockwise
            firstPage.Rotate = Rotation.on90;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"First page rotated and saved to '{outputPath}'.");
    }
}