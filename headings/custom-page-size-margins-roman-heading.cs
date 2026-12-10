// Create PDF with Custom Page Size, Margins and Roman Numeral Heading
//
// Demonstrates how to set a custom page size and margins, add a level‑1 heading with automatic
// Roman‑numeral numbering, and save the document as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "custom_page.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Custom page size (points)
            page.PageInfo.Width = 600;
            page.PageInfo.Height = 800;

            // Set margins: left, right, top, bottom (points)
            page.PageInfo.Margin = new MarginInfo(50, 50, 70, 70);

            // Create a heading with Roman‑numeral numbering
            Heading heading = new Heading(1); // level 1 heading
            heading.Text = "Project Overview";
            heading.IsAutoSequence = true; // enable automatic numbering
            heading.Style = NumberingStyle.NumeralsRomanUppercase;
            // Modify the existing TextState instance instead of assigning a new one
            heading.TextState.FontSize = 18;
            heading.TextState.FontStyle = FontStyles.Bold;

            page.Paragraphs.Add(heading);

            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
