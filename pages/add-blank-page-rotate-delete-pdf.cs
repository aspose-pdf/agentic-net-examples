// Add Blank Page, Rotate It, and Delete a PDF Page
//
// Demonstrates how to load a PDF, append a blank page, rotate that page 90° clockwise, remove page
// two, and save the result as a new file.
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
        const string outputPath = "RotateAddDelete.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the existing PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Add a blank page at the end of the document
                Page blankPage = doc.Pages.Add();

                // Rotate the newly added page 90 degrees clockwise using the correct API
                blankPage.Rotate = Rotation.on90;

                // Delete page number 2 (Aspose.Pdf uses 1‑based page indexing)
                if (doc.Pages.Count >= 2)
                {
                    doc.Pages.Delete(2);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
