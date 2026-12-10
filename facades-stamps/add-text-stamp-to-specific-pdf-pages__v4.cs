// Add Text Stamp to Specific PDF Pages
//
// Shows how to load a PDF, place a text stamp on pages 4 through 9 at a defined origin, and save
// the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "guide.pdf";
        const string outputPath = "guide_range.pdf";
        const string stampText = "Sample Text Stamp";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document using the high‑level API (Document)
        Document doc = new Document(inputPath);

        // Loop through the required page range (4‑9 inclusive)
        for (int pageNumber = 4; pageNumber <= 9; pageNumber++)
        {
            // Create a TextStamp for the current page
            TextStamp txtStamp = new TextStamp(stampText);

            // Position the stamp – XIndent/YIndent replace the removed SetOrigin method
            txtStamp.XIndent = 15; // distance from the left edge (in points)
            txtStamp.YIndent = 25; // distance from the bottom edge (in points)

            // Add the stamp to the specific page
            doc.Pages[pageNumber].AddStamp(txtStamp);
        }

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"Text stamp added to pages 4‑9 and saved as '{outputPath}'.");
    }
}
