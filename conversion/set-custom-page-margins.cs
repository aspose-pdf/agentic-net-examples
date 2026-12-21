// Create PDF with Custom Page Margins
//
// Demonstrates how to set custom page margins in a PDF using Aspose.Pdf by configuring
// PageInfo.Margin and adding text fragments.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "output.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page with custom margins (1 inch left/right, 0.5 inch top/bottom)
            Page page = doc.Pages.Add();
            // MarginInfo(left, bottom, right, top) – values are in points (1 inch = 72 points)
            page.PageInfo.Margin = new MarginInfo(72, 36, 72, 36);

            // Add a paragraph that respects the custom margins
            page.Paragraphs.Add(new TextFragment("Sample page with custom margins."));

            // Add additional text programmatically
            TextFragment tf = new TextFragment("Additional text added programmatically.");
            tf.Position = new Position(100, 700); // coordinates are relative to the page origin (bottom‑left)
            page.Paragraphs.Add(tf);

            // Save the resulting PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF with custom margins saved to '{pdfPath}'.");
    }
}
