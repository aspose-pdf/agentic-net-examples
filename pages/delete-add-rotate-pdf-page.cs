// Delete Page, Add Blank Page, and Rotate PDF Page
//
// Demonstrates loading a PDF, removing page four, appending a blank page, rotating it 90 degrees
// clockwise, and saving the result as DeleteAddRotate.pdf.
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
        const string outputPath = "DeleteAddRotate.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete page 4 (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count >= 4)
            {
                doc.Pages.Delete(4);
            }

            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Rotate the newly added page 90 degrees clockwise
            newPage.Rotate = Rotation.on90; // Rotation enum replaces the removed RotationAngle enum

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}
