// Resize and Rotate Page 7 of a PDF
//
// Shows how to open a PDF, set page 7 size to 400 × 600 points, rotate it 90 degrees clockwise, and
// save the modified document.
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
        const string outputPath = "SizeRotate7.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 7 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document does not contain a page 7.");
                return;
            }

            // Access page 7
            Page page = doc.Pages[7];

            // Set the page size to 400 x 600 points
            page.SetPageSize(400, 600);

            // Rotate the page 90 degrees clockwise using the Rotation enum
            page.Rotate = Rotation.on90;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
