// Add Blank Pages and Rotate Third Page in PDF
//
// Shows how to open an existing PDF, append three blank pages, rotate the third added page 90
// degrees clockwise, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";          // existing PDF to modify
        const string outputPath = "ThirdBlankRotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three blank pages at the end of the document
            doc.Pages.Add(); // first blank page
            doc.Pages.Add(); // second blank page
            doc.Pages.Add(); // third blank page

            // The third added page is now the last page in the collection
            // Rotate it 90 degrees clockwise using the Rotation enum
            Page thirdAddedPage = doc.Pages[doc.Pages.Count]; // 1‑based indexing
            thirdAddedPage.Rotate = Rotation.on90; // correct enum usage

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
