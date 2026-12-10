// Create PDF with Numbered Headings and Custom Margins
//
// Demonstrates how to create a PDF, set page margins, and add three headings each using a different
// numbering style before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Configure page margins (left, right, top, bottom) in points
            doc.PageInfo.Margin = new MarginInfo(50, 50, 50, 50);

            // Add a page (a new Document starts with no pages)
            Page page = doc.Pages.Add();

            // Local helper to add a heading with a given prefix (numbering style)
            void AddHeading(string prefix, string text)
            {
                TextFragment tf = new TextFragment($"{prefix} {text}");
                tf.TextState.FontSize = 16;
                tf.TextState.FontStyle = FontStyles.Bold;
                page.Paragraphs.Add(tf);
            }

            // First heading – Arabic numbering (1.)
            AddHeading("1.", "First Heading");

            // Second heading – Upper Roman numbering (I.)
            AddHeading("I.", "Second Heading");

            // Third heading – Lower Letter numbering (a.)
            AddHeading("a.", "Third Heading");

            // Save the final PDF document
            doc.Save("output.pdf");
        }

        Console.WriteLine("PDF created with three numbered headings and custom margins.");
    }
}
