// Move Stamp Annotation on PDF Page
//
// Loads a PDF, finds a stamp annotation on the second page, changes its lower‑left corner to the
// coordinates (150, 250) while keeping its original size, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for StampAnnotation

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 2 exists
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a second page.");
                return;
            }

            // Get page 2 (1‑based indexing)
            Page page = doc.Pages[2];

            // Ensure the page actually contains a stamp at the requested index
            if (page.Annotations.Count <= 1)
            {
                Console.Error.WriteLine("The second page does not contain a stamp at index 1.");
                return;
            }

            // Retrieve the stamp annotation (index 1 = second stamp, zero‑based collection)
            if (page.Annotations[1] is StampAnnotation stamp)
            {
                // Preserve the original width and height, change the lower‑left corner to (150,250)
                float width  = (float)stamp.Rect.Width;   // cast from double to float
                float height = (float)stamp.Rect.Height;  // cast from double to float
                stamp.Rect = new Rectangle(150, 250, width, height);
            }
            else
            {
                Console.Error.WriteLine("Annotation at index 1 is not a stamp.");
                return;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
