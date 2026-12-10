// Add Centered Bold TextStamp to PDF Page
//
// Shows how to load a PDF, create a TextStamp with bold 26‑point Arial text centered on the page,
// add it to the first page, and save the document.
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
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a TextStamp with the desired properties
            TextStamp stamp = new TextStamp("Sample Text");

            // Center the text horizontally (and optionally vertically)
            stamp.HorizontalAlignment = HorizontalAlignment.Center;
            stamp.VerticalAlignment   = VerticalAlignment.Center;

            // Configure the appearance of the text via the existing TextState object
            stamp.TextState.Font      = FontRepository.FindFont("Arial");
            stamp.TextState.FontSize  = 26;
            stamp.TextState.FontStyle = FontStyles.Bold;
            stamp.TextState.ForegroundColor = Color.Black;

            // Add the stamp to the page
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"TextStamp added and saved to '{outputPath}'.");
    }
}
