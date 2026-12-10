// Delete Page, Add Blank Page, and Rotate It in PDF
//
// Demonstrates loading a PDF, removing page 9, appending a blank page, rotating the new page 90°
// clockwise, and saving the result.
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
        const string outputPath = "DeleteAddRotate9.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete page 9 if it exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count >= 9)
            {
                doc.Pages.Delete(9);
            }

            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Rotate the newly added page 90 degrees clockwise using the Rotation enum
            newPage.Rotate = Rotation.on90;

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
