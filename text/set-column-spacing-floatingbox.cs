// Set Column Spacing for a FloatingBox in a PDF
//
// Loads an existing PDF, creates a FloatingBox with absolute positioning, configures column spacing
// via ColumnInfo, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // FloatingBox, ColumnInfo

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Define the rectangle area for the FloatingBox (left, bottom, width, height)
            float left = 100f;
            float bottom = 500f;
            float width = 300f;   // urx - llx
            float height = 200f;  // ury - lly

            // Create the FloatingBox with width & height (no 4‑arg ctor exists)
            FloatingBox floatingBox = new FloatingBox(width, height);

            // Position the box absolutely on the page
            floatingBox.PositioningMode = ParagraphPositioningMode.Absolute;
            floatingBox.Left = left;
            // Top is measured from the top edge of the page
            floatingBox.Top = page.PageInfo.Height - bottom - height;

            // Configure column spacing via ColumnInfo (string value required)
            floatingBox.ColumnInfo = new ColumnInfo
            {
                ColumnSpacing = "12" // spacing between columns in points
                // ColumnCount can be set if needed, e.g., ColumnCount = 2
            };

            // Add the FloatingBox to the page's paragraphs collection
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated column spacing to '{outputPath}'.");
    }
}
