// Add Blank Rotated Page to PDF
//
// Shows how to load an existing PDF, append a blank page, rotate it 90 degrees clockwise, and save
// the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";          // source PDF
        const string outputPath = "BlankRotated.pdf";   // result PDF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the existing PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Add a new blank page at the end of the document
                Page blankPage = doc.Pages.Add();

                // Rotate the newly added page 90 degrees clockwise using the core API
                blankPage.Rotate = Rotation.on90;

                // Save the modified document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
