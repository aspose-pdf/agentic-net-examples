// Add Custom Sized Rotated Blank Page to PDF
//
// Demonstrates how to open an existing PDF, append a new blank page with a custom size, rotate it
// 90 degrees, and save the result as a new file.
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
        const string outputPath = "CustomBlankRotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Set the page size to 450 x 650 points
            newPage.SetPageSize(450, 650);

            // Rotate the page 90 degrees clockwise
            newPage.Rotate = Rotation.on90;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
