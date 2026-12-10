// Add Left-Aligned Top Text Stamp to PDF Page 5
//
// Loads a PDF, creates a TextStamp with left horizontal and top vertical alignment (optionally
// justified), adds it to page 5, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // HorizontalAlignment, VerticalAlignment enums live here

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document contains fewer than 5 pages.");
                return;
            }

            // Create a TextStamp with the required alignment settings
            TextStamp stamp = new TextStamp("Sample Text")
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Top,
                // TextAlignment property is not available in older Aspose.Pdf versions.
                // If you upgrade to a version that includes Aspose.Pdf.Text.TextAlignment,
                // uncomment the line below:
                // TextAlignment = Aspose.Pdf.Text.TextAlignment.Justify
            };

            // Add the stamp to page 5
            Page page5 = doc.Pages[5];
            page5.AddStamp(stamp);

            // Save the modified PDF (no SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
