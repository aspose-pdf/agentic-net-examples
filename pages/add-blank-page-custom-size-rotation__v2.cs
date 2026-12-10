// Add Blank Page with Custom Size and Rotation to PDF
//
// Shows how to open an existing PDF, add a new blank page, set its size to 450 × 600 points, rotate
// it 90 degrees clockwise, and save the modified document.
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

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Set the page size to 450 x 600 points
            newPage.SetPageSize(450, 600);

            // Rotate the page 90 degrees clockwise using the core Rotate property
            newPage.Rotate = Rotation.on90;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
