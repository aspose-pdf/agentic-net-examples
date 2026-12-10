// Add Rotated Georgia Text Stamp to PDF Page
//
// The example loads a PDF, creates a TextStamp with Georgia font, dark blue color, rotates it 10
// degrees, adds it to page 2, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a page 2.");
                return;
            }

            // Create a TextStamp with the desired text
            TextStamp stamp = new TextStamp("Sample Text");

            // Set font to Georgia
            stamp.TextState.Font = FontRepository.FindFont("Georgia");
            stamp.TextState.FontSize = 12;

            // Set text color to DarkBlue (RGB 0,0,0.5)
            stamp.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(0, 0, 0.5);

            // Rotate the stamp by 10 degrees
            stamp.RotateAngle = 10;

            // Add the stamp to page 2
            Page page = doc.Pages[2];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with TextStamp to '{outputPath}'.");
    }
}