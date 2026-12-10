// Add Confidential Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with the text "Confidential" in Arial font, and
// applying it to the first page before saving the document.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a TextStamp with the desired text
            TextStamp stamp = new TextStamp("Confidential");

            // Set the font to Arial using the FontRepository
            stamp.TextState.Font = FontRepository.FindFont("Arial");

            // Optionally adjust appearance (size, color, alignment)
            stamp.TextState.FontSize = 24;
            stamp.TextState.ForegroundColor = Color.Red;
            stamp.HorizontalAlignment = HorizontalAlignment.Center;
            stamp.VerticalAlignment   = VerticalAlignment.Center;

            // Add the stamp to the page
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved stamped PDF to '{outputPath}'.");
    }
}