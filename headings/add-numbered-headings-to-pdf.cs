// Add Numbered Headings to a PDF Document
//
// Demonstrates how to create a PDF, set its page size, add Heading objects with different
// NumberingStyle values, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for NumberingStyle enum

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page and define its size (A4 in points)
            Page page = doc.Pages.Add();
            page.PageInfo.Width  = 595; // 8.27 inches * 72
            page.PageInfo.Height = 842; // 11.69 inches * 72

            // First heading – level 1, decimal (Arabic) numbering
            Heading heading1 = new Heading(1);
            heading1.Text = "First Heading";
            heading1.Style = NumberingStyle.NumeralsArabic; // decimal numbering: 1, 2, 3 ...
            page.Paragraphs.Add(heading1);

            // Second heading – level 2, lower‑roman numbering
            Heading heading2 = new Heading(2);
            heading2.Text = "Second Heading";
            heading2.Style = NumberingStyle.NumeralsRomanLowercase; // i, ii, iii ...
            page.Paragraphs.Add(heading2);

            // Save the PDF (Document.Save writes PDF by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
