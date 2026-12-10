// Rotate Fourth Page and Add Sized Blank Page
//
// The example loads a PDF, rotates the fourth page 90 degrees clockwise, adds a new blank page,
// sets its dimensions to 300 × 300 points, and saves the result.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Rotate the fourth page (1‑based indexing)
            if (doc.Pages.Count >= 4)
            {
                Page pageFour = doc.Pages[4];
                // Use the correct Rotate property with the Rotation enum
                pageFour.Rotate = Rotation.on90; // rotate 90° clockwise
            }
            else
            {
                Console.WriteLine("The document has fewer than 4 pages; skipping rotation.");
            }

            // Add a new blank page
            Page newPage = doc.Pages.Add();

            // Set the size of the new page to 300 × 300 points
            newPage.SetPageSize(300, 300); // width, height in points

            // Save the modified PDF (default PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
