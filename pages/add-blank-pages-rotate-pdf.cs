// Add Blank Pages and Rotate a PDF Page
//
// The example loads an existing PDF, appends three blank pages, rotates the second added page by 90
// degrees, and saves the result as BlankRotate.pdf.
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
        const string outputPath = "BlankRotate.pdf";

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
                // Remember the original page count (Aspose.Pdf uses 1‑based indexing)
                int originalCount = doc.Pages.Count;

                // Add three blank pages at the end of the document
                doc.Pages.Add(); // first blank page
                doc.Pages.Add(); // second blank page (to be rotated)
                doc.Pages.Add(); // third blank page

                // Rotate the second added page (index = originalCount + 2)
                Page pageToRotate = doc.Pages[originalCount + 2];
                pageToRotate.Rotate = Rotation.on90; // rotate 90 degrees clockwise

                // Save the modified PDF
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
