// Insert Empty Page and Copy BleedBox from Page 3
//
// Demonstrates how to add a new blank page to a PDF, copy the BleedBox rectangle from an existing
// page (page 3), and save the modified document using Aspose.Pdf.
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

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 3 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Source page whose BleedBox will be copied
            Page sourcePage = doc.Pages[3];

            // Insert a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Assign the BleedBox of the new page to match page 3
            newPage.BleedBox = sourcePage.BleedBox;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}