// Add Numbered Headings and Floating Box to PDF
//
// The example creates a PDF document, adds a level‑1 auto‑numbered heading directly on the page,
// then places a level‑2 heading with lower‑roman numbering inside a floating box, and saves the
// file.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Output file path (adjust as needed)
        const string outputPath = "output.pdf";

        // Ensure the output directory exists
        string outDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            Directory.CreateDirectory(outDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // 1. Add a main heading directly on the page
            // -------------------------------------------------
            // Heading level 1, auto‑numbered with Arabic (decimal) style
            Heading mainHeading = new Heading(1)
            {
                Text = "Main Document Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsArabic // decimal numbering
            };
            page.Paragraphs.Add(mainHeading);

            // -------------------------------------------------
            // 2. Add a heading inside a floating box with a different numbering style
            // -------------------------------------------------
            // Define the size of the floating box (width, height)
            float boxWidth = 200f;
            float boxHeight = 150f;
            FloatingBox box = new FloatingBox(boxWidth, boxHeight)
            {
                // Position the box absolutely on the page (coordinates are from the lower‑left corner)
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 350f,
                Top = 600f,
                // Optional visual styling for the box border
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // Heading level 2, auto‑numbered with lower‑roman style
            Heading boxHeading = new Heading(2)
            {
                Text = "Floating Box Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsRomanLowercase // lower‑roman numbering
            };
            box.Paragraphs.Add(boxHeading);

            // Add the floating box to the page
            page.Paragraphs.Add(box);

            // -------------------------------------------------
            // Save the document as PDF
            // -------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
