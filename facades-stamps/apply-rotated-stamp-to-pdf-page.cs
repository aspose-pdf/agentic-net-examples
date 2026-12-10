// Apply Rotated 250x250 Stamp to a PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, create a 250 × 250 TextStamp rotated 90°, and add it to
// page 44 before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document (core API, not the Facades one)
        Document doc = new Document(inputPath);

        // Create a stamp – here we use a TextStamp with an empty string.
        // The stamp size and rotation are set as required.
        TextStamp stamp = new TextStamp(" ")
        {
            Width = 250,          // stamp width in points
            Height = 250,         // stamp height in points
            RotateAngle = 90      // rotate 90 degrees clockwise
        };
        // Optional: set a transparent font so the stamp does not render visible text.
        stamp.TextState.Font = FontRepository.FindFont("Helvetica");
        stamp.TextState.FontSize = 0.1f; // practically invisible
        stamp.TextState.ForegroundColor = Color.Transparent;

        // Apply the stamp to page 44 (Aspose.Pdf pages are 1‑based).
        // Ensure the document has at least 44 pages; otherwise this will throw.
        doc.Pages[44].AddStamp(stamp);

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"Stamp applied and saved to '{outputPath}'.");
    }
}
