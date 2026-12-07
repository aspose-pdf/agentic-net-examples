using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "rotated_resized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least one page
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The document contains no pages.");
                return;
            }

            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Rotate the page 90 degrees clockwise using the Rotation enum
            page.Rotate = Rotation.on90;

            // Set the page size to 300 × 400 points
            page.SetPageSize(300, 400);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated and resized PDF saved to '{outputPath}'.");
    }
}
