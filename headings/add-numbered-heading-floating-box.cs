// Add Numbered Heading Inside a Floating Box Matching Page Margins
//
// Loads an existing PDF, creates a floating box that fits within the current page margins, inserts
// a level‑1 heading with automatic Arabic numbering, and saves the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work with the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Retrieve current page margins
            MarginInfo margins = page.PageInfo.Margin;

            // Create a floating box that fits within the existing margins
            FloatingBox floatingBox = new FloatingBox
            {
                // Width = page width minus left and right margins
                Width = page.PageInfo.Width - margins.Left - margins.Right,
                // Height can be set as needed; here we use an arbitrary value
                Height = 100,
                // Align the box to the top‑center of the page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                // Apply the same margins to the floating box
                Margin = new MarginInfo(margins.Left, margins.Right, margins.Top, margins.Bottom)
            };

            // Create a heading with automatic numbering (decimal style)
            Heading heading = new Heading(1); // level 1 heading
            heading.Text = "Sample Heading";
            // Enable automatic sequence numbering
            heading.IsAutoSequence = true;
            // Use Arabic (decimal) numbering style
            heading.Style = NumberingStyle.NumeralsArabic;
            // Visual styling – modify the existing TextState instance (read‑only property)
            heading.TextState.FontSize = 20;
            heading.TextState.FontStyle = FontStyles.Bold;

            // Add the heading to the floating box
            floatingBox.Paragraphs.Add(heading);

            // Insert the floating box into the page's paragraph collection
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
