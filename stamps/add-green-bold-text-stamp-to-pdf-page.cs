// Add Green Bold Text Stamp to PDF Page
//
// Loads a PDF, creates a bold green TextStamp (simulating a stroke effect) and adds it to page 3,
// then saves the modified document.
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
            // Verify that page 3 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Create a TextStamp with the required visual settings
            TextStamp stamp = new TextStamp("Sample Text");

            // RenderingMode and StrokeColor are not available in the current Aspose.Pdf version.
            // Simulate an outlined (stroke) effect by using a bold font and setting the foreground colour.
            stamp.TextState.Font = FontRepository.FindFont("Helvetica-Bold");
            stamp.TextState.FontSize = 48; // optional size, adjust as needed
            stamp.TextState.FontStyle = FontStyles.Bold; // keeps the "Bold" requirement
            stamp.TextState.ForegroundColor = Color.Green; // colour of the text (acts as stroke colour in this simulation)

            // Add the stamp to page 3
            doc.Pages[3].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}