// Create Two-Column Floating Box in PDF
//
// The example loads an existing PDF, creates an absolute-positioned floating box on the first page,
// configures it with two columns, adds text fragments that flow across the columns, and saves the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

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

            // Define the rectangle area for the floating box (llx, lly, urx, ury)
            // llx = 50, lly = 500, urx = 550, ury = 750
            // Width = urx - llx = 500, Height = ury - lly = 250
            float boxWidth = 500f;
            float boxHeight = 250f;

            // Create a floating box with absolute positioning
            FloatingBox floatingBox = new FloatingBox(boxWidth, boxHeight)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 50f,
                // Top is measured from the top of the page, so we subtract the upper‑right Y coordinate
                Top = page.PageInfo.Height - 750f
            };

            // Configure two columns inside the floating box using ColumnInfo (ColumnCount/ColumnGap do not exist)
            floatingBox.ColumnInfo = new ColumnInfo
            {
                ColumnCount = 2,
                // Optional: specify equal widths – if omitted the box will split the width automatically
                // ColumnWidths = "250 250",
                ColumnSpacing = "10" // spacing between columns as a string
            };

            // Add paragraphs; text will flow into the columns automatically
            floatingBox.Paragraphs.Add(new TextFragment("This is the first paragraph in column one. It contains some sample text to demonstrate column layout."));
            floatingBox.Paragraphs.Add(new TextFragment("Second paragraph continues in column one, showing how text flows within the same column."));
            floatingBox.Paragraphs.Add(new TextFragment("Now we start content for column two. The floating box will automatically move to the next column when the first is filled."));
            floatingBox.Paragraphs.Add(new TextFragment("Final paragraph in column two, completing the example of a two‑column floating box."));

            // Attach the floating box to the page
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF (no SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with floating box to '{outputPath}'.");
    }
}
