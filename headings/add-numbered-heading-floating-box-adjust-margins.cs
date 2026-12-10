// Add Numbered Heading in Floating Box and Adjust Page Margins
//
// The example loads an existing PDF, updates the page margins, creates a numbered heading using a
// TextFragment, places it inside a FloatingBox positioned absolutely on the first page, and saves
// the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing;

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

        using (Document doc = new Document(inputPath))
        {
            // ------------------------------------------------------------
            // Adjust page margins for all existing pages (1‑based indexing)
            // ------------------------------------------------------------
            foreach (Page page in doc.Pages)
            {
                page.PageInfo.Margin = new MarginInfo
                {
                    Top    = 50,
                    Bottom = 50,
                    Left   = 40,
                    Right  = 40
                };
            }

            // ------------------------------------------------------------
            // Create a heading using a TextFragment (ListItem does not exist)
            // ------------------------------------------------------------
            // Simulate a numbered heading by prefixing the number manually.
            TextFragment heading = new TextFragment("1. Heading Title");
            // Modify the existing TextState instance (property is read‑only)
            heading.TextState.Font = FontRepository.FindFont("Arial");
            heading.TextState.FontSize = 18;
            heading.TextState.FontStyle = FontStyles.Bold;
            heading.TextState.ForegroundColor = Color.Black;

            // ------------------------------------------------------------
            // Place the heading inside a floating box (use Width/Height ctor)
            // ------------------------------------------------------------
            const float boxWidth  = 500; // adjust as needed
            const float boxHeight = 60;  // enough height for the heading

            FloatingBox box = new FloatingBox(boxWidth, boxHeight)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 50,   // distance from the left edge of the page
                Top  = 800   // distance from the top edge of the page
            };

            // Add the heading directly – Paragraph class does not exist; use TextFragment.
            box.Paragraphs.Add(heading);

            // Insert the floating box onto the first page.
            doc.Pages[1].Paragraphs.Add(box);

            // ------------------------------------------------------------
            // Save the updated PDF
            // ------------------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
