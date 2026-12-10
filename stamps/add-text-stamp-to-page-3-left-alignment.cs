// Add Text Stamp with Left Horizontal Alignment to Page 3
//
// Loads a PDF, creates a TextStamp with left horizontal alignment (optionally right text
// alignment), adds it to page 3, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // optional, kept for other text‑related types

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Page indices are 1‑based; ensure page 3 exists
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Retrieve page 3
            Page page = doc.Pages[3];

            // Create a TextStamp with desired text
            TextStamp stamp = new TextStamp("Accessible stamp text");

            // Align the stamp to the left side of the page
            stamp.HorizontalAlignment = HorizontalAlignment.Left;

            // The TextAlignment enum is not available in older Aspose.Pdf versions.
            // If you upgrade to a newer version that includes Aspose.Pdf.Annotations.TextAlignment,
            // you can uncomment the line below and use the fully‑qualified enum.
            // stamp.TextAlignment = Aspose.Pdf.Annotations.TextAlignment.Right;

            // Add the stamp to the page
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
