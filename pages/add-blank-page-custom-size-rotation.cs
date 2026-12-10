// Add Blank Page with Custom Size and Rotation to PDF
//
// Demonstrates how to open an existing PDF, add a new blank page, set its dimensions to 350 × 450
// points, rotate it 90 degrees clockwise, and save the result.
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

            // Set the page size to 350 x 450 points
            newPage.PageInfo.Width = 350;
            newPage.PageInfo.Height = 450;

            // Rotate the page 90 degrees clockwise using the core API
            newPage.Rotate = Rotation.on90;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
