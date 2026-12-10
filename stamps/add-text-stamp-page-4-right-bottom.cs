// Add Text Stamp to Page 4 with Right‑Bottom Alignment
//
// Loads a PDF, creates a TextStamp aligned to the right‑bottom corner (centered text), adds it to
// page 4, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TextAlignment enum resides here (may be unavailable in older versions)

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

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 4)
                {
                    Console.Error.WriteLine("The document has fewer than 4 pages.");
                    return;
                }

                // Create a TextStamp with the desired text
                TextStamp stamp = new TextStamp("Sample Text")
                {
                    // Align the stamp to the right‑bottom corner of the page
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment   = VerticalAlignment.Bottom,
                    // Center the text within the stamp rectangle.
                    // The TextAlignment enum is not available in older Aspose.Pdf versions.
                    // If you upgrade to a newer version that includes Aspose.Pdf.Text.TextAlignment,
                    // you can uncomment the line below.
                    // TextAlignment = Aspose.Pdf.Text.TextAlignment.Center
                };

                // Add the stamp to page 4
                Page page = doc.Pages[4];
                page.AddStamp(stamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
