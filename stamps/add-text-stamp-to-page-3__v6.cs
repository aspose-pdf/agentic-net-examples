// Add Text Stamp to Page 3 of a PDF
//
// Demonstrates loading a PDF, creating a TextStamp with red color and 12‑point font, placing it on
// page 3, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // needed for FontRepository and Color

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 3 exists (pages are 1‑based)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Create a TextStamp and configure its visual appearance.
            // The current Aspose.Pdf version does not expose RenderingMode or StrokeColor on TextState.
            // To approximate an outlined effect we use a bold font and set the foreground color.
            TextStamp stamp = new TextStamp("Sample Text");
            stamp.TextState.Font = FontRepository.FindFont("Helvetica-Bold"); // bold font gives a thicker outline‑like look
            stamp.TextState.FontSize = 12;                                   // 12‑point font
            stamp.TextState.ForegroundColor = Color.Red;                     // red fill (outline not directly supported)

            // Add the stamp to page 3
            doc.Pages[3].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
