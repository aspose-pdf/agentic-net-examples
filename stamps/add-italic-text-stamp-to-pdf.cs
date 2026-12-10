// Add Italic Text Stamp to PDF Page
//
// Loads a PDF, creates a TextStamp with italic styling (simulated outline) and adds it to the first
// page, then saves the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp with the desired text
            TextStamp stamp = new TextStamp("Sample Text");

            // RenderingMode and StrokeColor are not available in the current Aspose.Pdf version.
            // To simulate an outlined effect we use a bold font. The text is set to Italic and black.
            stamp.TextState.Font = FontRepository.FindFont("Helvetica-Bold"); // bold font for outline simulation
            stamp.TextState.FontSize = 48; // optional size adjustment
            stamp.TextState.FontStyle = FontStyles.Italic; // italic style as requested
            stamp.TextState.ForegroundColor = Color.Black; // black color (fills the text)

            // Add the stamp to the first page (pages are 1‑based)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
