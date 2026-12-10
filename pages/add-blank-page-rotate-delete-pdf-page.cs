// Add Blank Page, Rotate, and Delete PDF Page
//
// Shows how to load a PDF, add a blank page, rotate it 90 degrees clockwise, delete the original
// first page, and save the modified document.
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
        const string outputPath = "RotateAddDelete1.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Rotate the newly added page 90 degrees clockwise using the Rotation enum
            newPage.Rotate = Rotation.on90;

            // Delete the original first page (pages are 1‑based)
            doc.Pages.Delete(1);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved as '{outputPath}'.");
    }
}
