// Add Numbered Headings with Uniform Margins to PDF
//
// Loads an existing PDF, applies the same margin on all sides, inserts two auto‑numbered headings
// using different numbering styles, and saves the modified document.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set uniform margins (left, right, top, bottom) in points
            doc.PageInfo.Margin = new MarginInfo(50, 50, 50, 50);

            // First heading: Decimal (Arabic) numbering style
            Heading heading1 = new Heading(1);
            heading1.Text = "First Heading";
            heading1.IsAutoSequence = true;
            heading1.Style = NumberingStyle.NumeralsArabic;
            // Modify the existing TextState instance instead of assigning a new one
            heading1.TextState.Font = FontRepository.FindFont("Arial");
            heading1.TextState.FontSize = 20;
            heading1.TextState.FontStyle = FontStyles.Bold;
            doc.Pages[1].Paragraphs.Add(heading1);

            // Second heading: Upper Roman numbering style
            Heading heading2 = new Heading(1);
            heading2.Text = "Second Heading";
            heading2.IsAutoSequence = true;
            heading2.Style = NumberingStyle.NumeralsRomanUppercase;
            heading2.TextState.Font = FontRepository.FindFont("Arial");
            heading2.TextState.FontSize = 18;
            heading2.TextState.FontStyle = FontStyles.Bold;
            doc.Pages[1].Paragraphs.Add(heading2);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
